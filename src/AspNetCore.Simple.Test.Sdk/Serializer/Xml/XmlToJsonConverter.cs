using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using System.Xml.Serialization;
using Extensions.Pack;

namespace AspNetCore.Simple.Test.Sdk.Serializer.Xml
{
    /// <summary>
    /// Turns an XML body into the json the same api would have written, so everything behind the call -
    /// deserializing TResult, the snapshot diff, placeholders, difference filters, the outputs - stays the
    /// one json path the sdk already has.
    ///
    /// <para>
    /// A plain XML-to-json mapping cannot know that <c>&lt;Emails&gt;</c> with one child is a list, that
    /// <c>&lt;Age&gt;99&lt;/Age&gt;</c> is a number or that <c>&lt;FirstName&gt;</c> is called
    /// <c>firstName</c> in json. The expected type knows all three, so the conversion walks the XML along
    /// it: collections become arrays, numbers and booleans keep their json type, names follow the api's
    /// <see cref="JsonSerializerOptions.PropertyNamingPolicy"/>, and a property XmlSerializer left out
    /// because it was null comes back as <c>null</c> - exactly what System.Text.Json writes.
    /// </para>
    ///
    /// <para>
    /// The current side of the diff has to stay the raw body (see JsonComparisonStep): an element the type
    /// does not model is NOT dropped. It is mapped without a type - repeated names become an array, a text
    /// that reads as a json number or boolean becomes one - so the diff still shows it.
    /// </para>
    /// </summary>
    internal static partial class XmlToJsonConverter
    {
        private static readonly XNamespace XsiNamespace = "http://www.w3.org/2001/XMLSchema-instance";

        private static readonly ConcurrentDictionary<Type, ImmutableList<XmlMappedProperty>> PropertyCache = new();

        /// <summary>Converts <paramref name="xml"/> into json shaped like <paramref name="targetType"/>.</summary>
        /// <exception cref="System.Xml.XmlException">The text is no well-formed XML.</exception>
        public static string Convert(string xml,
                                     Type targetType,
                                     JsonSerializerOptions jsonSerializerOptions)
        {
            var document = XDocument.Parse(xml, LoadOptions.None);

            if (document.Root.IsNull())
            {
                return string.Empty;
            }

            var node = ConvertElement(document.Root, targetType, jsonSerializerOptions);

            return node.IsNull() ? "null" : node.ToJsonString(jsonSerializerOptions);
        }

        /// <summary>Converts without a type - for a body whose type is unknown (an error, an unmodelled answer).</summary>
        public static string ConvertUntyped(string xml,
                                            JsonSerializerOptions jsonSerializerOptions)
        {
            return Convert(xml, typeof(object), jsonSerializerOptions);
        }

        private static JsonNode? ConvertElement(XElement element,
                                                Type type,
                                                JsonSerializerOptions options)
        {
            if (IsNil(element))
            {
                return null;
            }

            type = Nullable.GetUnderlyingType(type) ?? type;

            if (IsUntyped(type))
            {
                return ConvertUntypedElement(element, options);
            }

            if (IsSimple(type))
            {
                return ConvertSimple(element.Value, type, options);
            }

            if (TryGetDictionaryValueType(type, out var dictionaryValueType))
            {
                return ConvertDictionary(element, dictionaryValueType, options);
            }

            if (TryGetCollectionElementType(type, out var collectionElementType))
            {
                var array = new JsonArray();

                foreach (var child in element.Elements())
                {
                    array.Add(ConvertElement(child, collectionElementType, options));
                }

                return array;
            }

            return ConvertObject(element, type, options);
        }

        private static JsonObject ConvertObject(XElement element,
                                                Type type,
                                                JsonSerializerOptions options)
        {
            var result = new JsonObject();
            var properties = GetProperties(type);
            var nodes = ChildNodesOf(element).ToList();
            var consumed = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            // 1. Every modelled property, in declaration order - that is the order System.Text.Json writes
            foreach (var property in properties)
            {
                var matches = nodes.Where(node => property.XmlNames.Contains(node.Name)).ToList();

                if (matches.Count == 0)
                {
                    // XmlSerializer leaves a null reference out; System.Text.Json writes "name": null.
                    if (property.WritesNull(options))
                    {
                        result[property.JsonNameFor(options)] = null;
                    }

                    continue;
                }

                consumed.Add(matches[0].Name);

                result[property.JsonNameFor(options)] = matches[0].Element is { } matchedElement
                                                            ? ConvertElement(matchedElement, property.Type, options)
                                                            : ConvertSimple(matches[0].Text, Nullable.GetUnderlyingType(property.Type) ?? property.Type, options);
            }

            // 2. Whatever the type does not model - kept, so the diff can show it
            foreach (var group in nodes.Where(node => consumed.Contains(node.Name).IsFalse())
                                       .GroupBy(node => node.Name, StringComparer.OrdinalIgnoreCase))
            {
                var jsonName = options.PropertyNamingPolicy?.ConvertName(group.Key) ?? group.Key;

                result[jsonName] = ToUntypedNode(group.ToList(), options);
            }

            return result;
        }

        private static JsonObject ConvertDictionary(XElement element,
                                                    Type valueType,
                                                    JsonSerializerOptions options)
        {
            var result = new JsonObject();

            foreach (var child in element.Elements())
            {
                // DataContractSerializer writes <KeyValueOfstringint><Key/><Value/></KeyValueOf...>;
                // a hand written body uses the key as the element name.
                var keyElement = child.Elements().FirstOrDefault(e => e.Name.LocalName.EqualsTo("Key"));
                var valueElement = child.Elements().FirstOrDefault(e => e.Name.LocalName.EqualsTo("Value"));

                // An element name cannot hold every key ("filter[name]") - XmlConvert encodes it as
                // "filter_x005B_name_x005D_", and the key is the decoded name again.
                var (key, value) = keyElement.IsNotNull() && valueElement.IsNotNull()
                                       ? (keyElement.Value, valueElement)
                                       : (System.Xml.XmlConvert.DecodeName(child.Name.LocalName), child);

                // Dictionary keys are data, not member names - kept exactly as the api wrote them
                // (see ComparisonJsonOptions: renaming them is what made dictionary payloads permanently red)
                result[key] = ConvertElement(value, valueType, options);
            }

            return result;
        }

        private static JsonNode? ConvertUntypedElement(XElement element,
                                                       JsonSerializerOptions options)
        {
            if (IsNil(element))
            {
                return null;
            }

            var nodes = ChildNodesOf(element).ToList();

            if (nodes.Count == 0)
            {
                return InferValue(element.Value);
            }

            var result = new JsonObject();

            foreach (var group in nodes.GroupBy(node => node.Name, StringComparer.OrdinalIgnoreCase))
            {
                var jsonName = options.PropertyNamingPolicy?.ConvertName(group.Key) ?? group.Key;

                result[jsonName] = ToUntypedNode(group.ToList(), options);
            }

            return result;
        }

        private static JsonNode? ToUntypedNode(List<XmlChildNode> sameNamedNodes,
                                               JsonSerializerOptions options)
        {
            if (sameNamedNodes.Count == 1)
            {
                var single = sameNamedNodes[0];

                return single.Element.IsNotNull() ? ConvertUntypedElement(single.Element, options) : InferValue(single.Text);
            }

            var array = new JsonArray();

            foreach (var node in sameNamedNodes)
            {
                array.Add(node.Element.IsNotNull() ? ConvertUntypedElement(node.Element, options) : InferValue(node.Text));
            }

            return array;
        }

        private static JsonValue ConvertSimple(string text,
                                               Type type,
                                               JsonSerializerOptions options)
        {
            if (type == typeof(string) || type == typeof(char) || type == typeof(Guid) || type == typeof(Uri) ||
                type == typeof(DateTime) || type == typeof(DateTimeOffset) || type == typeof(DateOnly) || type == typeof(TimeOnly))
            {
                return JsonValue.Create(text);
            }

            if (type == typeof(bool))
            {
                return bool.TryParse(text, out var boolean) ? JsonValue.Create(boolean) : JsonValue.Create(text);
            }

            if (type.IsEnum)
            {
                return ConvertEnum(text, type, options);
            }

            if (type == typeof(float) || type == typeof(double))
            {
                return double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var floating)
                           ? JsonValue.Create(floating)
                           : JsonValue.Create(text);
            }

            if (type == typeof(decimal))
            {
                return decimal.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var number)
                           ? JsonValue.Create(number)
                           : JsonValue.Create(text);
            }

            if (type == typeof(ulong))
            {
                return ulong.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var unsigned)
                           ? JsonValue.Create(unsigned)
                           : JsonValue.Create(text);
            }

            if (type.IsPrimitive)
            {
                return long.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var integer)
                           ? JsonValue.Create(integer)
                           : JsonValue.Create(text);
            }

            // TimeSpan and the rest: System.Text.Json writes them as strings, too
            return JsonValue.Create(text);
        }

        private static JsonValue ConvertEnum(string text,
                                            Type type,
                                            JsonSerializerOptions options)
        {
            var writesNames = options.Converters.Any(converter => converter is JsonStringEnumConverter ||
                                                                  converter.GetType().Name.StartsWith("JsonStringEnumConverter", StringComparison.Ordinal)) ||
                              type.GetCustomAttribute<JsonConverterAttribute>().IsNotNull();

            if (writesNames)
            {
                return JsonValue.Create(text);
            }

            return Enum.TryParse(type, text, ignoreCase: true, out var value)
                       ? JsonValue.Create(System.Convert.ToInt64(value, CultureInfo.InvariantCulture))
                       : JsonValue.Create(text);
        }

        /// <summary>
        /// A text without a type: a json number or boolean literal becomes one, everything else stays a
        /// string. "007" stays "007" - json numbers have no leading zeros.
        /// </summary>
        private static JsonValue InferValue(string text)
        {
            if (text.EqualsTo("true") || text.EqualsTo("false"))
            {
                return JsonValue.Create(text.EqualsTo("true"));
            }

            if (JsonNumber().IsMatch(text))
            {
                if (long.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var integer))
                {
                    return JsonValue.Create(integer);
                }

                if (double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var floating))
                {
                    return JsonValue.Create(floating);
                }
            }

            return JsonValue.Create(text);
        }

        [GeneratedRegex(@"^-?(0|[1-9]\d*)(\.\d+)?([eE][+-]?\d+)?$", RegexOptions.CultureInvariant)]
        private static partial Regex JsonNumber();

        /// <summary>Child elements plus the attributes of the element - namespace declarations and xsi:* excluded.</summary>
        private static IEnumerable<XmlChildNode> ChildNodesOf(XElement element)
        {
            foreach (var attribute in element.Attributes())
            {
                if (attribute.IsNamespaceDeclaration || attribute.Name.Namespace == XsiNamespace)
                {
                    continue;
                }

                yield return new XmlChildNode(attribute.Name.LocalName, null, attribute.Value);
            }

            foreach (var child in element.Elements())
            {
                yield return new XmlChildNode(child.Name.LocalName, child, child.Value);
            }
        }

        private static bool IsNil(XElement element)
        {
            return element.Attribute(XsiNamespace + "nil")?.Value.EqualsTo("true") == true;
        }

        private static bool IsUntyped(Type type)
        {
            return type == typeof(object) || type == typeof(JsonElement) || typeof(JsonNode).IsAssignableFrom(type);
        }

        private static bool IsSimple(Type type)
        {
            return type.IsPrimitive || type.IsEnum ||
                   type == typeof(string) || type == typeof(decimal) || type == typeof(Guid) || type == typeof(Uri) ||
                   type == typeof(DateTime) || type == typeof(DateTimeOffset) || type == typeof(TimeSpan) ||
                   type == typeof(DateOnly) || type == typeof(TimeOnly);
        }

        private static bool TryGetDictionaryValueType(Type type,
                                                      out Type valueType)
        {
            var dictionaryInterface = (type.IsInterface ? [type] : Array.Empty<Type>())
                                      .Concat(type.GetInterfaces())
                                      .FirstOrDefault(i => i.IsGenericType &&
                                                           (i.GetGenericTypeDefinition() == typeof(IDictionary<,>) ||
                                                            i.GetGenericTypeDefinition() == typeof(IReadOnlyDictionary<,>)));

            valueType = dictionaryInterface?.GetGenericArguments()[1] ?? typeof(object);

            return dictionaryInterface.IsNotNull() || typeof(IDictionary).IsAssignableFrom(type);
        }

        private static bool TryGetCollectionElementType(Type type,
                                                        out Type elementType)
        {
            elementType = typeof(object);

            if (type == typeof(string))
            {
                return false;
            }

            if (type.IsArray)
            {
                elementType = type.GetElementType() ?? typeof(object);

                return true;
            }

            var enumerableInterface = (type.IsInterface ? [type] : Array.Empty<Type>())
                                      .Concat(type.GetInterfaces())
                                      .FirstOrDefault(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IEnumerable<>));

            if (enumerableInterface.IsNotNull())
            {
                elementType = enumerableInterface.GetGenericArguments()[0];

                return true;
            }

            return typeof(IEnumerable).IsAssignableFrom(type);
        }

        private static ImmutableList<XmlMappedProperty> GetProperties(Type type)
        {
            return PropertyCache.GetOrAdd(type, static t => t.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                                                             .Where(p => p.GetIndexParameters().Length == 0 && p.CanRead)
                                                             .Where(p => p.GetCustomAttribute<JsonExtensionDataAttribute>().IsNull())
                                                             .Where(p => p.GetCustomAttribute<JsonIgnoreAttribute>()?.Condition != JsonIgnoreCondition.Always)
                                                             .Select(XmlMappedProperty.From)
                                                             .ToImmutableList());
        }

        private sealed record XmlChildNode(string Name,
                                           XElement? Element,
                                           string Text);

        private sealed record XmlMappedProperty(PropertyInfo Property,
                                                Type Type,
                                                ImmutableHashSet<string> XmlNames,
                                                string ClrName,
                                                string? JsonNameOverride,
                                                JsonIgnoreCondition? IgnoreCondition)
        {
            public static XmlMappedProperty From(PropertyInfo property)
            {
                var names = new List<string> { property.Name };

                names.AddRange(property.GetCustomAttributes<XmlElementAttribute>().Select(a => a.ElementName).Where(n => n.IsNotNullOrWhiteSpace()));
                names.Add(property.GetCustomAttribute<XmlAttributeAttribute>()?.AttributeName ?? string.Empty);
                names.Add(property.GetCustomAttribute<XmlArrayAttribute>()?.ElementName ?? string.Empty);
                names.Add(property.GetCustomAttribute<DataMemberAttribute>()?.Name ?? string.Empty);

                var jsonNameOverride = property.GetCustomAttribute<JsonPropertyNameAttribute>()?.Name;

                return new XmlMappedProperty(property,
                                             property.PropertyType,
                                             names.Where(n => n.IsNotNullOrWhiteSpace()).ToImmutableHashSet(StringComparer.OrdinalIgnoreCase),
                                             property.Name,
                                             jsonNameOverride,
                                             property.GetCustomAttribute<JsonIgnoreAttribute>()?.Condition);
            }

            public string JsonNameFor(JsonSerializerOptions options)
            {
                return JsonNameOverride ?? options.PropertyNamingPolicy?.ConvertName(ClrName) ?? ClrName;
            }

            /// <summary>Would System.Text.Json write this property as <c>null</c> when it is null?</summary>
            public bool WritesNull(JsonSerializerOptions options)
            {
                var canBeNull = Type.IsValueType.IsFalse() || Nullable.GetUnderlyingType(Type).IsNotNull();

                if (canBeNull.IsFalse())
                {
                    return false;
                }

                var condition = IgnoreCondition ?? options.DefaultIgnoreCondition;

                return condition is not (JsonIgnoreCondition.WhenWritingNull or JsonIgnoreCondition.WhenWritingDefault);
            }
        }
    }
}