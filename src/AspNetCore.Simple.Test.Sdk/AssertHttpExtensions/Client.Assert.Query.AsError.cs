using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using AspNetCore.Simple.Test.Sdk.Http;
using Extensions.Pack;

namespace AspNetCore.Simple.Test.Sdk
{
    public static partial class HttpClientAssertExtensions
    {
        public static Task<TResult> AssertQueryAsErrorAsync<TResult>(this HttpClient client,
                                                                     string url,
                                                                     string expectedResult,
                                                                     bool writeResponse = false,
                                                                     bool skipEndpointValidation = false,
                                                                     HttpStatusCode? expectedHttpStatusCode = null,
                                                                     [CallerFilePath] string callerFilePath = "",
                                                                     [CallerMemberName] string callerMemberName = "",
                                                                     [CallerLineNumber] int callerLineNumber = 0)
        {
            return client.AssertQueryAsErrorAsync<TResult>(url: url,
                                                           expectedResult: expectedResult,
                                                           parameters: [],
                                                           callingAssembly: Assembly.GetCallingAssembly(),
                                                           writeResponse: writeResponse,
                                                           expectedResultParameterName: (expectedResult.Contains(".json") || expectedResult.Contains(".xml")) ? expectedResult : nameof(expectedResult),
                                                           skipEndpointValidation: skipEndpointValidation,
                                                           expectedHttpStatusCode: expectedHttpStatusCode,
                                                           callerFilePath: callerFilePath,
                                                           callerMemberName: callerMemberName,
                                                           callerLineNumber: callerLineNumber);
        }

        public static Task<TResult> AssertQueryAsErrorAsync<TResult>(this HttpClient client,
                                                                     string url,
                                                                     string expectedResult,
                                                                     (string Key, object? Value)[] parameters,
                                                                     bool writeResponse = false,
                                                                     [CallerArgumentExpression(nameof(expectedResult))]
                                                                     string expectedResultParameterName = "",
                                                                     bool skipEndpointValidation = false,
                                                                     HttpStatusCode? expectedHttpStatusCode = null,
                                                                     [CallerFilePath] string callerFilePath = "",
                                                                     [CallerMemberName] string callerMemberName = "",
                                                                     [CallerLineNumber] int callerLineNumber = 0)
        {
            return client.AssertQueryAsErrorAsync<TResult>(url: url,
                                                           expectedResult: expectedResult,
                                                           parameters: parameters,
                                                           callingAssembly: Assembly.GetCallingAssembly(),
                                                           writeResponse: writeResponse,
                                                           expectedResultParameterName: expectedResultParameterName,
                                                           skipEndpointValidation: skipEndpointValidation,
                                                           expectedHttpStatusCode: expectedHttpStatusCode,
                                                           callerFilePath: callerFilePath,
                                                           callerMemberName: callerMemberName,
                                                           callerLineNumber: callerLineNumber);
        }

        public static Task<TResult> AssertQueryAsErrorAsync<TResult>(this HttpClient client,
                                                                     string url,
                                                                     string expectedResult,
                                                                     Func<ImmutableList<Difference>, IEnumerable<Difference>> differenceFunc,
                                                                     bool writeResponse = false,
                                                                     Predicate<Difference>? differenceFilter = null,
                                                                     [CallerArgumentExpression(nameof(expectedResult))]
                                                                     string expectedResultParameterName = "",
                                                                     bool skipEndpointValidation = false,
                                                                     HttpStatusCode? expectedHttpStatusCode = null,
                                                                     [CallerFilePath] string callerFilePath = "",
                                                                     [CallerMemberName] string callerMemberName = "",
                                                                     [CallerLineNumber] int callerLineNumber = 0)
        {
            return client.AssertQueryAsErrorAsync<TResult>(url: url,
                                                           expectedResult: expectedResult,
                                                           differenceFunc: differenceFunc,
                                                           differenceFilter: differenceFilter,
                                                           parameters: [],
                                                           callingAssembly: Assembly.GetCallingAssembly(),
                                                           writeResponse: writeResponse,
                                                           expectedResultParameterName: expectedResultParameterName,
                                                           skipEndpointValidation: skipEndpointValidation,
                                                           expectedHttpStatusCode: expectedHttpStatusCode,
                                                           callerFilePath: callerFilePath,
                                                           callerMemberName: callerMemberName,
                                                           callerLineNumber: callerLineNumber);
        }

        public static Task<TResult> AssertQueryAsErrorAsync<TResult>(this HttpClient client,
                                                                     string url,
                                                                     string expectedResult,
                                                                     Func<ImmutableList<Difference>, IEnumerable<Difference>> differenceFunc,
                                                                     (string Key, object? Value)[] parameters,
                                                                     bool writeResponse = false,
                                                                     Predicate<Difference>? differenceFilter = null,
                                                                     [CallerArgumentExpression(nameof(expectedResult))]
                                                                     string expectedResultParameterName = "",
                                                                     bool skipEndpointValidation = false,
                                                                     HttpStatusCode? expectedHttpStatusCode = null,
                                                                     [CallerFilePath] string callerFilePath = "",
                                                                     [CallerMemberName] string callerMemberName = "",
                                                                     [CallerLineNumber] int callerLineNumber = 0)
        {
            return client.AssertQueryAsErrorAsync<TResult>(url: url,
                                                           expectedResult: expectedResult,
                                                           differenceFunc: differenceFunc,
                                                           differenceFilter: differenceFilter,
                                                           parameters: parameters,
                                                           callingAssembly: Assembly.GetCallingAssembly(),
                                                           writeResponse: writeResponse,
                                                           expectedResultParameterName: expectedResultParameterName,
                                                           skipEndpointValidation: skipEndpointValidation,
                                                           expectedHttpStatusCode: expectedHttpStatusCode,
                                                           callerFilePath: callerFilePath,
                                                           callerMemberName: callerMemberName,
                                                           callerLineNumber: callerLineNumber);
        }

        public static Task<TResult> AssertQueryAsErrorAsync<TResult>(this HttpClient client,
                                                                     string url,
                                                                     string expectedResult,
                                                                     Assembly callingAssembly,
                                                                     bool writeResponse = false,
                                                                     [CallerArgumentExpression(nameof(expectedResult))]
                                                                     string expectedResultParameterName = "",
                                                                     bool skipEndpointValidation = false,
                                                                     HttpStatusCode? expectedHttpStatusCode = null,
                                                                     [CallerFilePath] string callerFilePath = "",
                                                                     [CallerMemberName] string callerMemberName = "",
                                                                     [CallerLineNumber] int callerLineNumber = 0)
        {
            return client.AssertQueryAsErrorAsync<TResult>(url: url,
                                                           payloadAsJson: string.Empty,
                                                           expectedResult: expectedResult,
                                                           filterFunc: null,
                                                           differenceFunc: difference => difference,
                                                           parameters: [],
                                                           callingAssembly: callingAssembly,
                                                           writeResponse: writeResponse,
                                                           payloadAsJsonParameterName: string.Empty,
                                                           expectedResultParameterName: expectedResultParameterName,
                                                           skipEndpointValidation: skipEndpointValidation,
                                                           expectedHttpStatusCode: expectedHttpStatusCode,
                                                           callerFilePath: callerFilePath,
                                                           callerMemberName: callerMemberName,
                                                           callerLineNumber: callerLineNumber);
        }

        public static Task<TResult> AssertQueryAsErrorAsync<TResult>(this HttpClient client,
                                                                     string url,
                                                                     string expectedResult,
                                                                     (string Key, object? Value)[] parameters,
                                                                     Assembly callingAssembly,
                                                                     bool writeResponse = false,
                                                                     [CallerArgumentExpression(nameof(expectedResult))]
                                                                     string expectedResultParameterName = "",
                                                                     bool skipEndpointValidation = false,
                                                                     HttpStatusCode? expectedHttpStatusCode = null,
                                                                     [CallerFilePath] string callerFilePath = "",
                                                                     [CallerMemberName] string callerMemberName = "",
                                                                     [CallerLineNumber] int callerLineNumber = 0)
        {
            return client.AssertQueryAsErrorAsync<TResult>(url: url,
                                                           payloadAsJson: string.Empty,
                                                           expectedResult: expectedResult,
                                                           filterFunc: null,
                                                           differenceFunc: difference => difference,
                                                           parameters: parameters,
                                                           callingAssembly: callingAssembly,
                                                           writeResponse: writeResponse,
                                                           payloadAsJsonParameterName: string.Empty,
                                                           expectedResultParameterName: expectedResultParameterName,
                                                           skipEndpointValidation: skipEndpointValidation,
                                                           expectedHttpStatusCode: expectedHttpStatusCode,
                                                           callerFilePath: callerFilePath,
                                                           callerMemberName: callerMemberName,
                                                           callerLineNumber: callerLineNumber);
        }

        public static Task<TResult> AssertQueryAsErrorAsync<TResult>(this HttpClient client,
                                                                     string url,
                                                                     string expectedResult,
                                                                     Func<ImmutableList<Difference>, IEnumerable<Difference>> differenceFunc,
                                                                     Assembly callingAssembly,
                                                                     bool writeResponse = false,
                                                                     Predicate<Difference>? differenceFilter = null,
                                                                     [CallerArgumentExpression(nameof(expectedResult))]
                                                                     string expectedResultParameterName = "",
                                                                     bool skipEndpointValidation = false,
                                                                     HttpStatusCode? expectedHttpStatusCode = null,
                                                                     [CallerFilePath] string callerFilePath = "",
                                                                     [CallerMemberName] string callerMemberName = "",
                                                                     [CallerLineNumber] int callerLineNumber = 0)
        {
            return client.AssertQueryAsErrorAsync<TResult>(url: url,
                                                           payloadAsJson: string.Empty,
                                                           expectedResult: expectedResult,
                                                           filterFunc: null,
                                                           differenceFunc: differenceFunc,
                                                           differenceFilter: differenceFilter,
                                                           parameters: [],
                                                           callingAssembly: callingAssembly,
                                                           writeResponse: writeResponse,
                                                           payloadAsJsonParameterName: string.Empty,
                                                           expectedResultParameterName: expectedResultParameterName,
                                                           skipEndpointValidation: skipEndpointValidation,
                                                           expectedHttpStatusCode: expectedHttpStatusCode,
                                                           callerFilePath: callerFilePath,
                                                           callerMemberName: callerMemberName,
                                                           callerLineNumber: callerLineNumber);
        }

        public static Task<TResult> AssertQueryAsErrorAsync<TResult>(this HttpClient client,
                                                                     string url,
                                                                     string expectedResult,
                                                                     Func<ImmutableList<Difference>, IEnumerable<Difference>> differenceFunc,
                                                                     (string Key, object? Value)[] parameters,
                                                                     Assembly callingAssembly,
                                                                     bool writeResponse = false,
                                                                     Predicate<Difference>? differenceFilter = null,
                                                                     [CallerArgumentExpression(nameof(expectedResult))]
                                                                     string expectedResultParameterName = "",
                                                                     bool skipEndpointValidation = false,
                                                                     HttpStatusCode? expectedHttpStatusCode = null,
                                                                     [CallerFilePath] string callerFilePath = "",
                                                                     [CallerMemberName] string callerMemberName = "",
                                                                     [CallerLineNumber] int callerLineNumber = 0)
        {
            return client.AssertQueryAsErrorAsync<TResult>(url: url,
                                                           payloadAsJson: string.Empty,
                                                           expectedResult: expectedResult,
                                                           filterFunc: null,
                                                           differenceFunc: differenceFunc,
                                                           differenceFilter: differenceFilter,
                                                           parameters: parameters,
                                                           callingAssembly: callingAssembly,
                                                           writeResponse: writeResponse,
                                                           payloadAsJsonParameterName: string.Empty,
                                                           expectedResultParameterName: expectedResultParameterName,
                                                           skipEndpointValidation: skipEndpointValidation,
                                                           expectedHttpStatusCode: expectedHttpStatusCode,
                                                           callerFilePath: callerFilePath,
                                                           callerMemberName: callerMemberName,
                                                           callerLineNumber: callerLineNumber);
        }

        public static Task<TResult> AssertQueryAsErrorAsync<TResult>(this HttpClient client,
                                                                     string url,
                                                                     object payloadAsObject,
                                                                     string expectedResult,
                                                                     bool writeResponse = false,
                                                                     [CallerArgumentExpression(nameof(payloadAsObject))]
                                                                     string payloadAsObjectParameterName = "",
                                                                     [CallerArgumentExpression(nameof(expectedResult))]
                                                                     string expectedResultParameterName = "",
                                                                     bool skipEndpointValidation = false,
                                                                     HttpStatusCode? expectedHttpStatusCode = null,
                                                                     [CallerFilePath] string callerFilePath = "",
                                                                     [CallerMemberName] string callerMemberName = "",
                                                                     [CallerLineNumber] int callerLineNumber = 0)
        {
            var callingAssembly = Assembly.GetCallingAssembly();

            return client.AssertQueryAsErrorAsync<TResult>(url: url,
                                                           payloadAsJson: payloadAsObject.ToJson(JsonSerializerOptionsFor(callingAssembly)),
                                                           expectedResult: expectedResult,
                                                           parameters: [],
                                                           callingAssembly: callingAssembly,
                                                           writeResponse: writeResponse,
                                                           payloadAsJsonParameterName: payloadAsObjectParameterName,
                                                           expectedResultParameterName: expectedResultParameterName,
                                                           skipEndpointValidation: skipEndpointValidation,
                                                           expectedHttpStatusCode: expectedHttpStatusCode,
                                                           callerFilePath: callerFilePath,
                                                           callerMemberName: callerMemberName,
                                                           callerLineNumber: callerLineNumber);
        }

        public static Task<TResult> AssertQueryAsErrorAsync<TResult>(this HttpClient client,
                                                                     string url,
                                                                     object payloadAsObject,
                                                                     string expectedResult,
                                                                     (string Key, object? Value)[] parameters,
                                                                     bool writeResponse = false,
                                                                     [CallerArgumentExpression(nameof(payloadAsObject))]
                                                                     string payloadAsObjectParameterName = "",
                                                                     [CallerArgumentExpression(nameof(expectedResult))]
                                                                     string expectedResultParameterName = "",
                                                                     bool skipEndpointValidation = false,
                                                                     HttpStatusCode? expectedHttpStatusCode = null,
                                                                     [CallerFilePath] string callerFilePath = "",
                                                                     [CallerMemberName] string callerMemberName = "",
                                                                     [CallerLineNumber] int callerLineNumber = 0)
        {
            var callingAssembly = Assembly.GetCallingAssembly();

            return client.AssertQueryAsErrorAsync<TResult>(url: url,
                                                           payloadAsJson: payloadAsObject.ToJson(JsonSerializerOptionsFor(callingAssembly)),
                                                           expectedResult: expectedResult,
                                                           parameters: parameters,
                                                           callingAssembly: callingAssembly,
                                                           writeResponse: writeResponse,
                                                           payloadAsJsonParameterName: payloadAsObjectParameterName,
                                                           expectedResultParameterName: expectedResultParameterName,
                                                           skipEndpointValidation: skipEndpointValidation,
                                                           expectedHttpStatusCode: expectedHttpStatusCode,
                                                           callerFilePath: callerFilePath,
                                                           callerMemberName: callerMemberName,
                                                           callerLineNumber: callerLineNumber);
        }

        public static Task<TResult> AssertQueryAsErrorAsync<TResult>(this HttpClient client,
                                                                     string url,
                                                                     object payloadAsObject,
                                                                     string expectedResult,
                                                                     Func<ImmutableList<Difference>, IEnumerable<Difference>> differenceFunc,
                                                                     bool writeResponse = false,
                                                                     Predicate<Difference>? differenceFilter = null,
                                                                     [CallerArgumentExpression(nameof(payloadAsObject))]
                                                                     string payloadAsObjectParameterName = "",
                                                                     [CallerArgumentExpression(nameof(expectedResult))]
                                                                     string expectedResultParameterName = "",
                                                                     bool skipEndpointValidation = false,
                                                                     HttpStatusCode? expectedHttpStatusCode = null,
                                                                     [CallerFilePath] string callerFilePath = "",
                                                                     [CallerMemberName] string callerMemberName = "",
                                                                     [CallerLineNumber] int callerLineNumber = 0)
        {
            var callingAssembly = Assembly.GetCallingAssembly();

            return client.AssertQueryAsErrorAsync<TResult>(url: url,
                                                           payloadAsJson: payloadAsObject.ToJson(JsonSerializerOptionsFor(callingAssembly)),
                                                           expectedResult: expectedResult,
                                                           differenceFunc: differenceFunc,
                                                           differenceFilter: differenceFilter,
                                                           parameters: [],
                                                           callingAssembly: callingAssembly,
                                                           writeResponse: writeResponse,
                                                           payloadAsJsonParameterName: payloadAsObjectParameterName,
                                                           expectedResultParameterName: expectedResultParameterName,
                                                           skipEndpointValidation: skipEndpointValidation,
                                                           expectedHttpStatusCode: expectedHttpStatusCode,
                                                           callerFilePath: callerFilePath,
                                                           callerMemberName: callerMemberName,
                                                           callerLineNumber: callerLineNumber);
        }

        public static Task<TResult> AssertQueryAsErrorAsync<TResult>(this HttpClient client,
                                                                     string url,
                                                                     object payloadAsObject,
                                                                     string expectedResult,
                                                                     Func<ImmutableList<Difference>, IEnumerable<Difference>> differenceFunc,
                                                                     (string Key, object? Value)[] parameters,
                                                                     bool writeResponse = false,
                                                                     Predicate<Difference>? differenceFilter = null,
                                                                     [CallerArgumentExpression(nameof(payloadAsObject))]
                                                                     string payloadAsObjectParameterName = "",
                                                                     [CallerArgumentExpression(nameof(expectedResult))]
                                                                     string expectedResultParameterName = "",
                                                                     bool skipEndpointValidation = false,
                                                                     HttpStatusCode? expectedHttpStatusCode = null,
                                                                     [CallerFilePath] string callerFilePath = "",
                                                                     [CallerMemberName] string callerMemberName = "",
                                                                     [CallerLineNumber] int callerLineNumber = 0)
        {
            var callingAssembly = Assembly.GetCallingAssembly();

            return client.AssertQueryAsErrorAsync<TResult>(url: url,
                                                           payloadAsJson: payloadAsObject.ToJson(JsonSerializerOptionsFor(callingAssembly)),
                                                           expectedResult: expectedResult,
                                                           differenceFunc: differenceFunc,
                                                           differenceFilter: differenceFilter,
                                                           parameters: parameters,
                                                           callingAssembly: callingAssembly,
                                                           writeResponse: writeResponse,
                                                           payloadAsJsonParameterName: payloadAsObjectParameterName,
                                                           expectedResultParameterName: expectedResultParameterName,
                                                           skipEndpointValidation: skipEndpointValidation,
                                                           expectedHttpStatusCode: expectedHttpStatusCode,
                                                           callerFilePath: callerFilePath,
                                                           callerMemberName: callerMemberName,
                                                           callerLineNumber: callerLineNumber);
        }

        public static Task<TResult> AssertQueryAsErrorAsync<TResult>(this HttpClient client,
                                                                     string url,
                                                                     string payloadAsJson,
                                                                     string expectedResult,
                                                                     bool writeResponse = false,
                                                                     [CallerArgumentExpression(nameof(payloadAsJson))]
                                                                     string payloadAsJsonParameterName = "",
                                                                     [CallerArgumentExpression(nameof(expectedResult))]
                                                                     string expectedResultParameterName = "",
                                                                     bool skipEndpointValidation = false,
                                                                     HttpStatusCode? expectedHttpStatusCode = null,
                                                                     [CallerFilePath] string callerFilePath = "",
                                                                     [CallerMemberName] string callerMemberName = "",
                                                                     [CallerLineNumber] int callerLineNumber = 0)
        {
            return client.AssertQueryAsErrorAsync<TResult>(url: url,
                                                           payloadAsJson: payloadAsJson,
                                                           expectedResult: expectedResult,
                                                           parameters: [],
                                                           callingAssembly: Assembly.GetCallingAssembly(),
                                                           writeResponse: writeResponse,
                                                           payloadAsJsonParameterName: payloadAsJsonParameterName,
                                                           expectedResultParameterName: expectedResultParameterName,
                                                           skipEndpointValidation: skipEndpointValidation,
                                                           expectedHttpStatusCode: expectedHttpStatusCode,
                                                           callerFilePath: callerFilePath,
                                                           callerMemberName: callerMemberName,
                                                           callerLineNumber: callerLineNumber);
        }

        public static Task<TResult> AssertQueryAsErrorAsync<TResult>(this HttpClient client,
                                                                     string url,
                                                                     string payloadAsJson,
                                                                     string expectedResult,
                                                                     (string Key, object? Value)[] parameters,
                                                                     bool writeResponse = false,
                                                                     [CallerArgumentExpression(nameof(payloadAsJson))]
                                                                     string payloadAsJsonParameterName = "",
                                                                     [CallerArgumentExpression(nameof(expectedResult))]
                                                                     string expectedResultParameterName = "",
                                                                     bool skipEndpointValidation = false,
                                                                     HttpStatusCode? expectedHttpStatusCode = null,
                                                                     [CallerFilePath] string callerFilePath = "",
                                                                     [CallerMemberName] string callerMemberName = "",
                                                                     [CallerLineNumber] int callerLineNumber = 0)
        {
            var callingAssembly = Assembly.GetCallingAssembly();

            return client.AssertQueryAsErrorAsync<TResult>(url: url,
                                                           payloadAsJson: payloadAsJson,
                                                           expectedResult: expectedResult,
                                                           parameters: parameters,
                                                           callingAssembly: callingAssembly,
                                                           writeResponse: writeResponse,
                                                           payloadAsJsonParameterName: payloadAsJsonParameterName,
                                                           expectedResultParameterName: expectedResultParameterName,
                                                           skipEndpointValidation: skipEndpointValidation,
                                                           expectedHttpStatusCode: expectedHttpStatusCode,
                                                           callerFilePath: callerFilePath,
                                                           callerMemberName: callerMemberName,
                                                           callerLineNumber: callerLineNumber);
        }

        public static Task<TResult> AssertQueryAsErrorAsync<TResult>(this HttpClient client,
                                                                     string url,
                                                                     string payloadAsJson,
                                                                     string expectedResult,
                                                                     Func<ImmutableList<Difference>, IEnumerable<Difference>> differenceFunc,
                                                                     bool writeResponse = false,
                                                                     Predicate<Difference>? differenceFilter = null,
                                                                     [CallerArgumentExpression(nameof(payloadAsJson))]
                                                                     string payloadAsJsonParameterName = "",
                                                                     [CallerArgumentExpression(nameof(expectedResult))]
                                                                     string expectedResultParameterName = "",
                                                                     bool skipEndpointValidation = false,
                                                                     HttpStatusCode? expectedHttpStatusCode = null,
                                                                     [CallerFilePath] string callerFilePath = "",
                                                                     [CallerMemberName] string callerMemberName = "",
                                                                     [CallerLineNumber] int callerLineNumber = 0)
        {
            return client.AssertQueryAsErrorAsync<TResult>(url: url,
                                                           payloadAsJson: payloadAsJson,
                                                           expectedResult: expectedResult,
                                                           differenceFunc: differenceFunc,
                                                           differenceFilter: differenceFilter,
                                                           parameters: [],
                                                           callingAssembly: Assembly.GetCallingAssembly(),
                                                           writeResponse: writeResponse,
                                                           payloadAsJsonParameterName: payloadAsJsonParameterName,
                                                           expectedResultParameterName: expectedResultParameterName,
                                                           skipEndpointValidation: skipEndpointValidation,
                                                           expectedHttpStatusCode: expectedHttpStatusCode,
                                                           callerFilePath: callerFilePath,
                                                           callerMemberName: callerMemberName,
                                                           callerLineNumber: callerLineNumber);
        }

        public static Task<TResult> AssertQueryAsErrorAsync<TResult>(this HttpClient client,
                                                                     string url,
                                                                     string payloadAsJson,
                                                                     string expectedResult,
                                                                     Func<ImmutableList<Difference>, IEnumerable<Difference>> differenceFunc,
                                                                     (string Key, object? Value)[] parameters,
                                                                     bool writeResponse = false,
                                                                     Predicate<Difference>? differenceFilter = null,
                                                                     [CallerArgumentExpression(nameof(payloadAsJson))]
                                                                     string payloadAsJsonParameterName = "",
                                                                     [CallerArgumentExpression(nameof(expectedResult))]
                                                                     string expectedResultParameterName = "",
                                                                     bool skipEndpointValidation = false,
                                                                     HttpStatusCode? expectedHttpStatusCode = null,
                                                                     [CallerFilePath] string callerFilePath = "",
                                                                     [CallerMemberName] string callerMemberName = "",
                                                                     [CallerLineNumber] int callerLineNumber = 0)
        {
            return client.AssertQueryAsErrorAsync<TResult>(url: url,
                                                           payloadAsJson: payloadAsJson,
                                                           expectedResult: expectedResult,
                                                           differenceFunc: differenceFunc,
                                                           differenceFilter: differenceFilter,
                                                           parameters: parameters,
                                                           callingAssembly: Assembly.GetCallingAssembly(),
                                                           writeResponse: writeResponse,
                                                           payloadAsJsonParameterName: payloadAsJsonParameterName,
                                                           expectedResultParameterName: expectedResultParameterName,
                                                           skipEndpointValidation: skipEndpointValidation,
                                                           expectedHttpStatusCode: expectedHttpStatusCode,
                                                           callerFilePath: callerFilePath,
                                                           callerMemberName: callerMemberName,
                                                           callerLineNumber: callerLineNumber);
        }

        public static Task<TResult> AssertQueryAsErrorAsync<TResult>(this HttpClient client,
                                                                     string url,
                                                                     object payloadAsObject,
                                                                     string expectedResult,
                                                                     Assembly callingAssembly,
                                                                     bool writeResponse = false,
                                                                     [CallerArgumentExpression(nameof(payloadAsObject))]
                                                                     string payloadAsObjectParameterName = "",
                                                                     [CallerArgumentExpression(nameof(expectedResult))]
                                                                     string expectedResultParameterName = "",
                                                                     bool skipEndpointValidation = false,
                                                                     HttpStatusCode? expectedHttpStatusCode = null,
                                                                     [CallerFilePath] string callerFilePath = "",
                                                                     [CallerMemberName] string callerMemberName = "",
                                                                     [CallerLineNumber] int callerLineNumber = 0)
        {
            return client.AssertQueryAsErrorAsync<TResult>(url: url,
                                                           payloadAsJson: payloadAsObject.ToJson(JsonSerializerOptionsFor(callingAssembly)),
                                                           expectedResult: expectedResult,
                                                           filterFunc: null,
                                                           differenceFunc: difference => difference,
                                                           parameters: [],
                                                           callingAssembly: callingAssembly,
                                                           writeResponse: writeResponse,
                                                           payloadAsJsonParameterName: payloadAsObjectParameterName,
                                                           expectedResultParameterName: expectedResultParameterName,
                                                           skipEndpointValidation: skipEndpointValidation,
                                                           expectedHttpStatusCode: expectedHttpStatusCode,
                                                           callerFilePath: callerFilePath,
                                                           callerMemberName: callerMemberName,
                                                           callerLineNumber: callerLineNumber);
        }

        public static Task<TResult> AssertQueryAsErrorAsync<TResult>(this HttpClient client,
                                                                     string url,
                                                                     object payloadAsObject,
                                                                     string expectedResult,
                                                                     (string Key, object? Value)[] parameters,
                                                                     Assembly callingAssembly,
                                                                     bool writeResponse = false,
                                                                     [CallerArgumentExpression(nameof(payloadAsObject))]
                                                                     string payloadAsObjectParameterName = "",
                                                                     [CallerArgumentExpression(nameof(expectedResult))]
                                                                     string expectedResultParameterName = "",
                                                                     bool skipEndpointValidation = false,
                                                                     HttpStatusCode? expectedHttpStatusCode = null,
                                                                     [CallerFilePath] string callerFilePath = "",
                                                                     [CallerMemberName] string callerMemberName = "",
                                                                     [CallerLineNumber] int callerLineNumber = 0)
        {
            return client.AssertQueryAsErrorAsync<TResult>(url: url,
                                                           payloadAsJson: payloadAsObject.ToJson(JsonSerializerOptionsFor(callingAssembly)),
                                                           expectedResult: expectedResult,
                                                           filterFunc: null,
                                                           differenceFunc: difference => difference,
                                                           parameters: parameters,
                                                           callingAssembly: callingAssembly,
                                                           writeResponse: writeResponse,
                                                           payloadAsJsonParameterName: payloadAsObjectParameterName,
                                                           expectedResultParameterName: expectedResultParameterName,
                                                           skipEndpointValidation: skipEndpointValidation,
                                                           expectedHttpStatusCode: expectedHttpStatusCode,
                                                           callerFilePath: callerFilePath,
                                                           callerMemberName: callerMemberName,
                                                           callerLineNumber: callerLineNumber);
        }

        public static Task<TResult> AssertQueryAsErrorAsync<TResult>(this HttpClient client,
                                                                     string url,
                                                                     object payloadAsObject,
                                                                     string expectedResult,
                                                                     Func<ImmutableList<Difference>, IEnumerable<Difference>> differenceFunc,
                                                                     Assembly callingAssembly,
                                                                     bool writeResponse = false,
                                                                     Predicate<Difference>? differenceFilter = null,
                                                                     [CallerArgumentExpression(nameof(payloadAsObject))]
                                                                     string payloadAsObjectParameterName = "",
                                                                     [CallerArgumentExpression(nameof(expectedResult))]
                                                                     string expectedResultParameterName = "",
                                                                     bool skipEndpointValidation = false,
                                                                     HttpStatusCode? expectedHttpStatusCode = null,
                                                                     [CallerFilePath] string callerFilePath = "",
                                                                     [CallerMemberName] string callerMemberName = "",
                                                                     [CallerLineNumber] int callerLineNumber = 0)
        {
            return client.AssertQueryAsErrorAsync<TResult>(url: url,
                                                           payloadAsJson: payloadAsObject.ToJson(JsonSerializerOptionsFor(callingAssembly)),
                                                           expectedResult: expectedResult,
                                                           filterFunc: null,
                                                           differenceFunc: differenceFunc,
                                                           differenceFilter: differenceFilter,
                                                           parameters: [],
                                                           callingAssembly: callingAssembly,
                                                           writeResponse: writeResponse,
                                                           payloadAsJsonParameterName: payloadAsObjectParameterName,
                                                           expectedResultParameterName: expectedResultParameterName,
                                                           skipEndpointValidation: skipEndpointValidation,
                                                           expectedHttpStatusCode: expectedHttpStatusCode,
                                                           callerFilePath: callerFilePath,
                                                           callerMemberName: callerMemberName,
                                                           callerLineNumber: callerLineNumber);
        }

        public static Task<TResult> AssertQueryAsErrorAsync<TResult>(this HttpClient client,
                                                                     string url,
                                                                     object payloadAsObject,
                                                                     string expectedResult,
                                                                     Func<ImmutableList<Difference>, IEnumerable<Difference>> differenceFunc,
                                                                     (string Key, object? Value)[] parameters,
                                                                     Assembly callingAssembly,
                                                                     bool writeResponse = false,
                                                                     Predicate<Difference>? differenceFilter = null,
                                                                     [CallerArgumentExpression(nameof(payloadAsObject))]
                                                                     string payloadAsObjectParameterName = "",
                                                                     [CallerArgumentExpression(nameof(expectedResult))]
                                                                     string expectedResultParameterName = "",
                                                                     bool skipEndpointValidation = false,
                                                                     HttpStatusCode? expectedHttpStatusCode = null,
                                                                     [CallerFilePath] string callerFilePath = "",
                                                                     [CallerMemberName] string callerMemberName = "",
                                                                     [CallerLineNumber] int callerLineNumber = 0)
        {
            return client.AssertQueryAsErrorAsync<TResult>(url: url,
                                                           payloadAsJson: payloadAsObject.ToJson(JsonSerializerOptionsFor(callingAssembly)),
                                                           expectedResult: expectedResult,
                                                           filterFunc: null,
                                                           differenceFunc: differenceFunc,
                                                           differenceFilter: differenceFilter,
                                                           parameters: parameters,
                                                           callingAssembly: callingAssembly,
                                                           writeResponse: writeResponse,
                                                           payloadAsJsonParameterName: payloadAsObjectParameterName,
                                                           expectedResultParameterName: expectedResultParameterName,
                                                           skipEndpointValidation: skipEndpointValidation,
                                                           expectedHttpStatusCode: expectedHttpStatusCode,
                                                           callerFilePath: callerFilePath,
                                                           callerMemberName: callerMemberName,
                                                           callerLineNumber: callerLineNumber);
        }

        public static Task<TResult> AssertQueryAsErrorAsync<TResult>(this HttpClient client,
                                                                     string url,
                                                                     string payloadAsJson,
                                                                     string expectedResult,
                                                                     Assembly callingAssembly,
                                                                     bool writeResponse = false,
                                                                     [CallerArgumentExpression(nameof(payloadAsJson))]
                                                                     string payloadAsJsonParameterName = "",
                                                                     [CallerArgumentExpression(nameof(expectedResult))]
                                                                     string expectedResultParameterName = "",
                                                                     bool skipEndpointValidation = false,
                                                                     HttpStatusCode? expectedHttpStatusCode = null,
                                                                     [CallerFilePath] string callerFilePath = "",
                                                                     [CallerMemberName] string callerMemberName = "",
                                                                     [CallerLineNumber] int callerLineNumber = 0)
        {
            return client.AssertQueryAsErrorAsync<TResult>(url: url,
                                                           payloadAsJson: payloadAsJson,
                                                           expectedResult: expectedResult,
                                                           filterFunc: null,
                                                           differenceFunc: difference => difference,
                                                           parameters: [],
                                                           callingAssembly: callingAssembly,
                                                           writeResponse: writeResponse,
                                                           payloadAsJsonParameterName: payloadAsJsonParameterName,
                                                           expectedResultParameterName: expectedResultParameterName,
                                                           skipEndpointValidation: skipEndpointValidation,
                                                           expectedHttpStatusCode: expectedHttpStatusCode,
                                                           callerFilePath: callerFilePath,
                                                           callerMemberName: callerMemberName,
                                                           callerLineNumber: callerLineNumber);
        }

        public static Task<TResult> AssertQueryAsErrorAsync<TResult>(this HttpClient client,
                                                                     string url,
                                                                     string payloadAsJson,
                                                                     string expectedResult,
                                                                     (string Key, object? Value)[] parameters,
                                                                     Assembly callingAssembly,
                                                                     bool writeResponse = false,
                                                                     [CallerArgumentExpression(nameof(payloadAsJson))]
                                                                     string payloadAsJsonParameterName = "",
                                                                     [CallerArgumentExpression(nameof(expectedResult))]
                                                                     string expectedResultParameterName = "",
                                                                     bool skipEndpointValidation = false,
                                                                     HttpStatusCode? expectedHttpStatusCode = null,
                                                                     [CallerFilePath] string callerFilePath = "",
                                                                     [CallerMemberName] string callerMemberName = "",
                                                                     [CallerLineNumber] int callerLineNumber = 0)
        {
            return client.AssertQueryAsErrorAsync<TResult>(url: url,
                                                           payloadAsJson: payloadAsJson,
                                                           expectedResult: expectedResult,
                                                           filterFunc: null,
                                                           differenceFunc: difference => difference,
                                                           parameters: parameters,
                                                           callingAssembly: callingAssembly,
                                                           writeResponse: writeResponse,
                                                           payloadAsJsonParameterName: payloadAsJsonParameterName,
                                                           expectedResultParameterName: expectedResultParameterName,
                                                           skipEndpointValidation: skipEndpointValidation,
                                                           expectedHttpStatusCode: expectedHttpStatusCode,
                                                           callerFilePath: callerFilePath,
                                                           callerMemberName: callerMemberName,
                                                           callerLineNumber: callerLineNumber);
        }

        public static Task<TResult> AssertQueryAsErrorAsync<TResult>(this HttpClient client,
                                                                     string url,
                                                                     string payloadAsJson,
                                                                     string expectedResult,
                                                                     Func<ImmutableList<Difference>, IEnumerable<Difference>> differenceFunc,
                                                                     Assembly callingAssembly,
                                                                     bool writeResponse = false,
                                                                     Predicate<Difference>? differenceFilter = null,
                                                                     [CallerArgumentExpression(nameof(payloadAsJson))]
                                                                     string payloadAsJsonParameterName = "",
                                                                     [CallerArgumentExpression(nameof(expectedResult))]
                                                                     string expectedResultParameterName = "",
                                                                     bool skipEndpointValidation = false,
                                                                     HttpStatusCode? expectedHttpStatusCode = null,
                                                                     [CallerFilePath] string callerFilePath = "",
                                                                     [CallerMemberName] string callerMemberName = "",
                                                                     [CallerLineNumber] int callerLineNumber = 0)
        {
            return client.AssertQueryAsErrorAsync<TResult>(url: url,
                                                           payloadAsJson: payloadAsJson,
                                                           expectedResult: expectedResult,
                                                           filterFunc: null,
                                                           differenceFunc: differenceFunc,
                                                           differenceFilter: differenceFilter,
                                                           parameters: [],
                                                           callingAssembly: callingAssembly,
                                                           writeResponse: writeResponse,
                                                           payloadAsJsonParameterName: payloadAsJsonParameterName,
                                                           expectedResultParameterName: expectedResultParameterName,
                                                           skipEndpointValidation: skipEndpointValidation,
                                                           expectedHttpStatusCode: expectedHttpStatusCode,
                                                           callerFilePath: callerFilePath,
                                                           callerMemberName: callerMemberName,
                                                           callerLineNumber: callerLineNumber);
        }

        public static Task<TResult> AssertQueryAsErrorAsync<TResult>(this HttpClient client,
                                                                     string url,
                                                                     string payloadAsJson,
                                                                     string expectedResult,
                                                                     Func<ImmutableList<Difference>, IEnumerable<Difference>> differenceFunc,
                                                                     (string Key, object? Value)[] parameters,
                                                                     Assembly callingAssembly,
                                                                     bool writeResponse = false,
                                                                     Predicate<Difference>? differenceFilter = null,
                                                                     [CallerArgumentExpression(nameof(payloadAsJson))]
                                                                     string payloadAsJsonParameterName = "",
                                                                     [CallerArgumentExpression(nameof(expectedResult))]
                                                                     string expectedResultParameterName = "",
                                                                     bool skipEndpointValidation = false,
                                                                     HttpStatusCode? expectedHttpStatusCode = null,
                                                                     [CallerFilePath] string callerFilePath = "",
                                                                     [CallerMemberName] string callerMemberName = "",
                                                                     [CallerLineNumber] int callerLineNumber = 0)
        {
            return client.AssertQueryAsErrorAsync<TResult>(url: url,
                                                           payloadAsJson: payloadAsJson,
                                                           expectedResult: expectedResult,
                                                           filterFunc: null,
                                                           differenceFunc: differenceFunc,
                                                           differenceFilter: differenceFilter,
                                                           parameters: parameters,
                                                           callingAssembly: callingAssembly,
                                                           writeResponse: writeResponse,
                                                           payloadAsJsonParameterName: payloadAsJsonParameterName,
                                                           expectedResultParameterName: expectedResultParameterName,
                                                           skipEndpointValidation: skipEndpointValidation,
                                                           expectedHttpStatusCode: expectedHttpStatusCode,
                                                           callerFilePath: callerFilePath,
                                                           callerMemberName: callerMemberName,
                                                           callerLineNumber: callerLineNumber);
        }

        public static Task<TResult> AssertQueryAsErrorAsync<TResult>(this HttpClient client,
                                                                     string url,
                                                                     string payloadAsJson,
                                                                     string expectedResult,
                                                                     Func<TResult?, TResult?>? filterFunc,
                                                                     bool writeResponse = false,
                                                                     [CallerArgumentExpression(nameof(payloadAsJson))]
                                                                     string payloadAsJsonParameterName = "",
                                                                     [CallerArgumentExpression(nameof(expectedResult))]
                                                                     string expectedResultParameterName = "",
                                                                     bool skipEndpointValidation = false,
                                                                     HttpStatusCode? expectedHttpStatusCode = null,
                                                                     [CallerFilePath] string callerFilePath = "",
                                                                     [CallerMemberName] string callerMemberName = "",
                                                                     [CallerLineNumber] int callerLineNumber = 0)
        {
            return client.AssertQueryAsErrorAsync(url: url,
                                                  payloadAsJson: payloadAsJson,
                                                  expectedResult: expectedResult,
                                                  filterFunc: filterFunc,
                                                  parameters: [],
                                                  callingAssembly: Assembly.GetCallingAssembly(),
                                                  writeResponse: writeResponse,
                                                  payloadAsJsonParameterName: payloadAsJsonParameterName,
                                                  expectedResultParameterName: expectedResultParameterName,
                                                  skipEndpointValidation: skipEndpointValidation,
                                                  callerFilePath: callerFilePath,
                                                  callerMemberName: callerMemberName,
                                                  callerLineNumber: callerLineNumber);
        }

        public static Task<TResult> AssertQueryAsErrorAsync<TResult>(this HttpClient client,
                                                                     string url,
                                                                     string payloadAsJson,
                                                                     string expectedResult,
                                                                     Func<TResult?, TResult?>? filterFunc,
                                                                     (string Key, object? Value)[] parameters,
                                                                     bool writeResponse = false,
                                                                     [CallerArgumentExpression(nameof(payloadAsJson))]
                                                                     string payloadAsJsonParameterName = "",
                                                                     [CallerArgumentExpression(nameof(expectedResult))]
                                                                     string expectedResultParameterName = "",
                                                                     bool skipEndpointValidation = false,
                                                                     HttpStatusCode? expectedHttpStatusCode = null,
                                                                     [CallerFilePath] string callerFilePath = "",
                                                                     [CallerMemberName] string callerMemberName = "",
                                                                     [CallerLineNumber] int callerLineNumber = 0)
        {
            return client.AssertQueryAsErrorAsync(url: url,
                                                  payloadAsJson: payloadAsJson,
                                                  expectedResult: expectedResult,
                                                  filterFunc: filterFunc,
                                                  parameters: parameters,
                                                  callingAssembly: Assembly.GetCallingAssembly(),
                                                  writeResponse: writeResponse,
                                                  payloadAsJsonParameterName: payloadAsJsonParameterName,
                                                  expectedResultParameterName: expectedResultParameterName,
                                                  skipEndpointValidation: skipEndpointValidation,
                                                  callerFilePath: callerFilePath,
                                                  callerMemberName: callerMemberName,
                                                  callerLineNumber: callerLineNumber);
        }

        public static Task<TResult> AssertQueryAsErrorAsync<TResult>(this HttpClient client,
                                                                     string url,
                                                                     string payloadAsJson,
                                                                     string expectedResult,
                                                                     Func<TResult?, TResult?>? filterFunc,
                                                                     Assembly callingAssembly,
                                                                     bool writeResponse = false,
                                                                     [CallerArgumentExpression(nameof(payloadAsJson))]
                                                                     string payloadAsJsonParameterName = "",
                                                                     [CallerArgumentExpression(nameof(expectedResult))]
                                                                     string expectedResultParameterName = "",
                                                                     bool skipEndpointValidation = false,
                                                                     HttpStatusCode? expectedHttpStatusCode = null,
                                                                     [CallerFilePath] string callerFilePath = "",
                                                                     [CallerMemberName] string callerMemberName = "",
                                                                     [CallerLineNumber] int callerLineNumber = 0)
        {
            return client.AssertQueryAsErrorAsync(url: url,
                                                  payloadAsJson: payloadAsJson,
                                                  expectedResult: expectedResult,
                                                  filterFunc: filterFunc,
                                                  differenceFunc: difference => difference,
                                                  parameters: [],
                                                  callingAssembly: callingAssembly,
                                                  writeResponse: writeResponse,
                                                  payloadAsJsonParameterName: payloadAsJsonParameterName,
                                                  expectedResultParameterName: expectedResultParameterName,
                                                  skipEndpointValidation: skipEndpointValidation,
                                                  callerFilePath: callerFilePath,
                                                  callerMemberName: callerMemberName,
                                                  callerLineNumber: callerLineNumber);
        }

        public static Task<TResult> AssertQueryAsErrorAsync<TResult>(this HttpClient client,
                                                                     string url,
                                                                     string payloadAsJson,
                                                                     string expectedResult,
                                                                     Func<TResult?, TResult?>? filterFunc,
                                                                     (string Key, object? Value)[] parameters,
                                                                     Assembly callingAssembly,
                                                                     bool writeResponse = false,
                                                                     [CallerArgumentExpression(nameof(payloadAsJson))]
                                                                     string payloadAsJsonParameterName = "",
                                                                     [CallerArgumentExpression(nameof(expectedResult))]
                                                                     string expectedResultParameterName = "",
                                                                     bool skipEndpointValidation = false,
                                                                     HttpStatusCode? expectedHttpStatusCode = null,
                                                                     [CallerFilePath] string callerFilePath = "",
                                                                     [CallerMemberName] string callerMemberName = "",
                                                                     [CallerLineNumber] int callerLineNumber = 0)
        {
            return client.AssertQueryAsErrorAsync(url: url,
                                                  payloadAsJson: payloadAsJson,
                                                  expectedResult: expectedResult,
                                                  filterFunc: filterFunc,
                                                  differenceFunc: difference => difference,
                                                  parameters: parameters,
                                                  callingAssembly: callingAssembly,
                                                  writeResponse: writeResponse,
                                                  payloadAsJsonParameterName: payloadAsJsonParameterName,
                                                  expectedResultParameterName: expectedResultParameterName,
                                                  skipEndpointValidation: skipEndpointValidation,
                                                  callerFilePath: callerFilePath,
                                                  callerMemberName: callerMemberName,
                                                  callerLineNumber: callerLineNumber);
        }

        public static Task<TResult> AssertQueryAsErrorAsync<TResult>(this HttpClient client,
                                                                     string url,
                                                                     string payloadAsJson,
                                                                     string expectedResult,
                                                                     Func<TResult?, TResult?>? filterFunc,
                                                                     Func<ImmutableList<Difference>, IEnumerable<Difference>> differenceFunc,
                                                                     Assembly callingAssembly,
                                                                     bool writeResponse = false,
                                                                     Predicate<Difference>? differenceFilter = null,
                                                                     [CallerArgumentExpression(nameof(payloadAsJson))]
                                                                     string payloadAsJsonParameterName = "",
                                                                     [CallerArgumentExpression(nameof(expectedResult))]
                                                                     string expectedResultParameterName = "",
                                                                     bool skipEndpointValidation = false,
                                                                     HttpStatusCode? expectedHttpStatusCode = null,
                                                                     [CallerFilePath] string callerFilePath = "",
                                                                     [CallerMemberName] string callerMemberName = "",
                                                                     [CallerLineNumber] int callerLineNumber = 0)
        {
            return client.AssertQueryAsErrorAsync(url: url,
                                                  payloadAsJson: payloadAsJson,
                                                  expectedResult: expectedResult,
                                                  filterFunc: filterFunc,
                                                  differenceFunc: differenceFunc,
                                                  differenceFilter: differenceFilter,
                                                  parameters: [],
                                                  callingAssembly: callingAssembly,
                                                  writeResponse: writeResponse,
                                                  payloadAsJsonParameterName: payloadAsJsonParameterName,
                                                  expectedResultParameterName: expectedResultParameterName,
                                                  skipEndpointValidation: skipEndpointValidation,
                                                  callerFilePath: callerFilePath,
                                                  callerMemberName: callerMemberName,
                                                  callerLineNumber: callerLineNumber);
        }

        // MAXIMUM OVERLOAD
        public static Task<TResult> AssertQueryAsErrorAsync<TResult>(this HttpClient client,
                                                                     string url,
                                                                     string payloadAsJson,
                                                                     string expectedResult,
                                                                     Func<TResult?, TResult?>? filterFunc,
                                                                     Func<ImmutableList<Difference>, IEnumerable<Difference>> differenceFunc,
                                                                     (string Key, object? Value)[] parameters,
                                                                     Assembly callingAssembly,
                                                                     bool writeResponse = false,
                                                                     Predicate<Difference>? differenceFilter = null,
                                                                     [CallerArgumentExpression(nameof(payloadAsJson))]
                                                                     string payloadAsJsonParameterName = "",
                                                                     [CallerArgumentExpression(nameof(expectedResult))]
                                                                     string expectedResultParameterName = "",
                                                                     bool skipEndpointValidation = false,
                                                                     HttpStatusCode? expectedHttpStatusCode = null,
                                                                     [CallerFilePath] string callerFilePath = "",
                                                                     [CallerMemberName] string callerMemberName = "",
                                                                     [CallerLineNumber] int callerLineNumber = 0)
        {
            return client.AssertHttpCallAsync(url: url,
                                              payloadAsJson: payloadAsJson,
                                              expectedResult: expectedResult,
                                              filterFunc: filterFunc,
                                              httpMethod: HttpMethodExtensions.Query,
                                              differenceFunc: differenceFunc,
                                              differenceFilter: differenceFilter,
                                              parameters: parameters,
                                              callingAssembly: callingAssembly,
                                              payloadAsJsonParameterName: payloadAsJsonParameterName,
                                              expectedResultParameterName: expectedResultParameterName,
                                              skipEndpointValidation: skipEndpointValidation,
                                              callerFilePath: callerFilePath,
                                              isSuccessStatusCode: false,
                                              writeResponse: writeResponse,
                                              callerMemberName: callerMemberName,
                                              callerLineNumber: callerLineNumber);
        }

        // differenceFilter-only twin: differenceFilter usable without an explicit differenceFunc
        public static Task<TResult> AssertQueryAsErrorAsync<TResult>(this HttpClient client,
                                                                     string url,
                                                                     string expectedResult,
                                                                     Predicate<Difference>? differenceFilter,
                                                                     bool writeResponse = false,
                                                                     [CallerArgumentExpression(nameof(expectedResult))]
                                                                     string expectedResultParameterName = "",
                                                                     bool skipEndpointValidation = false,
                                                                     HttpStatusCode? expectedHttpStatusCode = null,
                                                                     [CallerFilePath] string callerFilePath = "",
                                                                     [CallerMemberName] string callerMemberName = "",
                                                                     [CallerLineNumber] int callerLineNumber = 0)
        {
            return client.AssertQueryAsErrorAsync<TResult>(url: url,
                                                           expectedResult: expectedResult,
                                                           differenceFunc: difference => difference,
                                                           differenceFilter: differenceFilter,
                                                           parameters: [],
                                                           callingAssembly: Assembly.GetCallingAssembly(),
                                                           writeResponse: writeResponse,
                                                           expectedResultParameterName: expectedResultParameterName,
                                                           skipEndpointValidation: skipEndpointValidation,
                                                           expectedHttpStatusCode: expectedHttpStatusCode,
                                                           callerFilePath: callerFilePath,
                                                           callerMemberName: callerMemberName,
                                                           callerLineNumber: callerLineNumber);
        }

        // differenceFilter-only twin: differenceFilter usable without an explicit differenceFunc
        public static Task<TResult> AssertQueryAsErrorAsync<TResult>(this HttpClient client,
                                                                     string url,
                                                                     string expectedResult,
                                                                     (string Key, object? Value)[] parameters,
                                                                     Predicate<Difference>? differenceFilter,
                                                                     bool writeResponse = false,
                                                                     [CallerArgumentExpression(nameof(expectedResult))]
                                                                     string expectedResultParameterName = "",
                                                                     bool skipEndpointValidation = false,
                                                                     HttpStatusCode? expectedHttpStatusCode = null,
                                                                     [CallerFilePath] string callerFilePath = "",
                                                                     [CallerMemberName] string callerMemberName = "",
                                                                     [CallerLineNumber] int callerLineNumber = 0)
        {
            return client.AssertQueryAsErrorAsync<TResult>(url: url,
                                                           expectedResult: expectedResult,
                                                           differenceFunc: difference => difference,
                                                           differenceFilter: differenceFilter,
                                                           parameters: parameters,
                                                           callingAssembly: Assembly.GetCallingAssembly(),
                                                           writeResponse: writeResponse,
                                                           expectedResultParameterName: expectedResultParameterName,
                                                           skipEndpointValidation: skipEndpointValidation,
                                                           expectedHttpStatusCode: expectedHttpStatusCode,
                                                           callerFilePath: callerFilePath,
                                                           callerMemberName: callerMemberName,
                                                           callerLineNumber: callerLineNumber);
        }

        // differenceFilter-only twin: differenceFilter usable without an explicit differenceFunc
        public static Task<TResult> AssertQueryAsErrorAsync<TResult>(this HttpClient client,
                                                                     string url,
                                                                     object payloadAsObject,
                                                                     string expectedResult,
                                                                     Predicate<Difference>? differenceFilter,
                                                                     bool writeResponse = false,
                                                                     [CallerArgumentExpression(nameof(payloadAsObject))]
                                                                     string payloadAsObjectParameterName = "",
                                                                     [CallerArgumentExpression(nameof(expectedResult))]
                                                                     string expectedResultParameterName = "",
                                                                     bool skipEndpointValidation = false,
                                                                     HttpStatusCode? expectedHttpStatusCode = null,
                                                                     [CallerFilePath] string callerFilePath = "",
                                                                     [CallerMemberName] string callerMemberName = "",
                                                                     [CallerLineNumber] int callerLineNumber = 0)
        {
            var callingAssembly = Assembly.GetCallingAssembly();

            return client.AssertQueryAsErrorAsync<TResult>(url: url,
                                                           payloadAsJson: payloadAsObject.ToJson(JsonSerializerOptionsFor(callingAssembly)),
                                                           expectedResult: expectedResult,
                                                           differenceFunc: difference => difference,
                                                           differenceFilter: differenceFilter,
                                                           parameters: [],
                                                           callingAssembly: callingAssembly,
                                                           writeResponse: writeResponse,
                                                           payloadAsJsonParameterName: payloadAsObjectParameterName,
                                                           expectedResultParameterName: expectedResultParameterName,
                                                           skipEndpointValidation: skipEndpointValidation,
                                                           expectedHttpStatusCode: expectedHttpStatusCode,
                                                           callerFilePath: callerFilePath,
                                                           callerMemberName: callerMemberName,
                                                           callerLineNumber: callerLineNumber);
        }

        // differenceFilter-only twin: differenceFilter usable without an explicit differenceFunc
        public static Task<TResult> AssertQueryAsErrorAsync<TResult>(this HttpClient client,
                                                                     string url,
                                                                     object payloadAsObject,
                                                                     string expectedResult,
                                                                     (string Key, object? Value)[] parameters,
                                                                     Predicate<Difference>? differenceFilter,
                                                                     bool writeResponse = false,
                                                                     [CallerArgumentExpression(nameof(payloadAsObject))]
                                                                     string payloadAsObjectParameterName = "",
                                                                     [CallerArgumentExpression(nameof(expectedResult))]
                                                                     string expectedResultParameterName = "",
                                                                     bool skipEndpointValidation = false,
                                                                     HttpStatusCode? expectedHttpStatusCode = null,
                                                                     [CallerFilePath] string callerFilePath = "",
                                                                     [CallerMemberName] string callerMemberName = "",
                                                                     [CallerLineNumber] int callerLineNumber = 0)
        {
            var callingAssembly = Assembly.GetCallingAssembly();

            return client.AssertQueryAsErrorAsync<TResult>(url: url,
                                                           payloadAsJson: payloadAsObject.ToJson(JsonSerializerOptionsFor(callingAssembly)),
                                                           expectedResult: expectedResult,
                                                           differenceFunc: difference => difference,
                                                           differenceFilter: differenceFilter,
                                                           parameters: parameters,
                                                           callingAssembly: callingAssembly,
                                                           writeResponse: writeResponse,
                                                           payloadAsJsonParameterName: payloadAsObjectParameterName,
                                                           expectedResultParameterName: expectedResultParameterName,
                                                           skipEndpointValidation: skipEndpointValidation,
                                                           expectedHttpStatusCode: expectedHttpStatusCode,
                                                           callerFilePath: callerFilePath,
                                                           callerMemberName: callerMemberName,
                                                           callerLineNumber: callerLineNumber);
        }

        // differenceFilter-only twin: differenceFilter usable without an explicit differenceFunc
        public static Task<TResult> AssertQueryAsErrorAsync<TResult>(this HttpClient client,
                                                                     string url,
                                                                     string payloadAsJson,
                                                                     string expectedResult,
                                                                     Predicate<Difference>? differenceFilter,
                                                                     bool writeResponse = false,
                                                                     [CallerArgumentExpression(nameof(payloadAsJson))]
                                                                     string payloadAsJsonParameterName = "",
                                                                     [CallerArgumentExpression(nameof(expectedResult))]
                                                                     string expectedResultParameterName = "",
                                                                     bool skipEndpointValidation = false,
                                                                     HttpStatusCode? expectedHttpStatusCode = null,
                                                                     [CallerFilePath] string callerFilePath = "",
                                                                     [CallerMemberName] string callerMemberName = "",
                                                                     [CallerLineNumber] int callerLineNumber = 0)
        {
            return client.AssertQueryAsErrorAsync<TResult>(url: url,
                                                           payloadAsJson: payloadAsJson,
                                                           expectedResult: expectedResult,
                                                           differenceFunc: difference => difference,
                                                           differenceFilter: differenceFilter,
                                                           parameters: [],
                                                           callingAssembly: Assembly.GetCallingAssembly(),
                                                           writeResponse: writeResponse,
                                                           payloadAsJsonParameterName: payloadAsJsonParameterName,
                                                           expectedResultParameterName: expectedResultParameterName,
                                                           skipEndpointValidation: skipEndpointValidation,
                                                           expectedHttpStatusCode: expectedHttpStatusCode,
                                                           callerFilePath: callerFilePath,
                                                           callerMemberName: callerMemberName,
                                                           callerLineNumber: callerLineNumber);
        }

        // differenceFilter-only twin: differenceFilter usable without an explicit differenceFunc
        public static Task<TResult> AssertQueryAsErrorAsync<TResult>(this HttpClient client,
                                                                     string url,
                                                                     string payloadAsJson,
                                                                     string expectedResult,
                                                                     (string Key, object? Value)[] parameters,
                                                                     Predicate<Difference>? differenceFilter,
                                                                     bool writeResponse = false,
                                                                     [CallerArgumentExpression(nameof(payloadAsJson))]
                                                                     string payloadAsJsonParameterName = "",
                                                                     [CallerArgumentExpression(nameof(expectedResult))]
                                                                     string expectedResultParameterName = "",
                                                                     bool skipEndpointValidation = false,
                                                                     HttpStatusCode? expectedHttpStatusCode = null,
                                                                     [CallerFilePath] string callerFilePath = "",
                                                                     [CallerMemberName] string callerMemberName = "",
                                                                     [CallerLineNumber] int callerLineNumber = 0)
        {
            return client.AssertQueryAsErrorAsync<TResult>(url: url,
                                                           payloadAsJson: payloadAsJson,
                                                           expectedResult: expectedResult,
                                                           differenceFunc: difference => difference,
                                                           differenceFilter: differenceFilter,
                                                           parameters: parameters,
                                                           callingAssembly: Assembly.GetCallingAssembly(),
                                                           writeResponse: writeResponse,
                                                           payloadAsJsonParameterName: payloadAsJsonParameterName,
                                                           expectedResultParameterName: expectedResultParameterName,
                                                           skipEndpointValidation: skipEndpointValidation,
                                                           expectedHttpStatusCode: expectedHttpStatusCode,
                                                           callerFilePath: callerFilePath,
                                                           callerMemberName: callerMemberName,
                                                           callerLineNumber: callerLineNumber);
        }
    }
}