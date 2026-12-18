using System;
using System.Collections.Generic;

namespace Controllers.Xml.Api.Persons
{
    // XmlSerializer needs a public parameterless constructor and cannot read ImmutableList or a dictionary.
    // The json sample's records keep their positional shape (the tests construct them the same way) and get
    // a parameterless constructor plus List<T> - the minimum an XML api needs.

    public sealed record Person(long Id,
                                string Name,
                                string FirstName,
                                int Age,
                                List<Email> Emails)
    {
        public Person() : this(0, string.Empty, string.Empty, 0, [])
        {
        }
    }

    /// <summary>
    /// A person MINUS <c>emails</c>. Declared as the response type of the lean endpoint, which writes a
    /// full <see cref="Person"/> anyway - so the body carries a field this type does not model.
    /// </summary>
    public sealed record PersonWithoutEmails(long Id,
                                             string Name,
                                             string FirstName,
                                             int Age)
    {
        public PersonWithoutEmails() : this(0, string.Empty, string.Empty, 0)
        {
        }
    }

    public sealed record Email(string EmailAddress,
                               string Type)
    {
        public Email() : this(string.Empty, string.Empty)
        {
        }
    }

    /// <summary>Response of the echo-header action — carries back the correlation id it received.</summary>
    public sealed record EchoHeaderResponse(string CorrelationId)
    {
        public EchoHeaderResponse() : this(string.Empty)
        {
        }
    }

    /// <summary>
    /// Response of the echo-query action. XmlSerializer cannot write the dictionary - the action writes the
    /// XML by hand (one element per key), and the sdk reads it back into this very type.
    /// </summary>
    public sealed record EchoQueryResponse(string RawQuery,
                                           IReadOnlyDictionary<string, string[]> Values);

    /// <summary>
    /// Response of the echo-authorization action: <c>"(absent)"</c> when the request carried no
    /// <c>Authorization</c> header, otherwise its value.
    /// </summary>
    public sealed record EchoAuthorizationResponse(string Authorization)
    {
        public EchoAuthorizationResponse() : this(string.Empty)
        {
        }
    }

    /// <summary>The request body of <c>POST persons/echo-request</c>.</summary>
    public sealed record EchoRequestBody(string Name)
    {
        public EchoRequestBody() : this(string.Empty)
        {
        }
    }

    /// <summary>Response of <c>POST persons/echo-request</c> — the correlation id header and the body name.</summary>
    public sealed record EchoRequestResponse(string CorrelationId,
                                             string Name)
    {
        public EchoRequestResponse() : this(string.Empty, string.Empty)
        {
        }
    }

    public sealed record DeletePersonResponse(long Id,
                                              string Name,
                                              string FirstName,
                                              bool Deleted,
                                              DateTime DeletedAt)
    {
        public DeletePersonResponse() : this(0, string.Empty, string.Empty, false, default)
        {
        }
    }

    public sealed record PersonSearchRequest(string? Name,
                                             int? MinAge,
                                             int? MaxAge)
    {
        public PersonSearchRequest() : this(null, null, null)
        {
        }
    }

    /// <summary>The anonymous error body of the json sample - XmlSerializer cannot write anonymous types.</summary>
    public sealed record ErrorMessage(int StatusCode,
                                      string Message)
    {
        public ErrorMessage() : this(0, string.Empty)
        {
        }
    }
}