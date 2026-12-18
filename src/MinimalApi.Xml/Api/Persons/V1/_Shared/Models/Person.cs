using System.Collections.Generic;

namespace MinimalApi.Xml.Api.Persons.V1
{
    public sealed record Person(long Id,
                                string Name,
                                string FirstName,
                                int Age,
                                List<Email> Emails)
    {
        public Person() : this(0, string.Empty, string.Empty, 0, [])
        {
        }

        /// <summary>Minimal api binds json only - the XML body is read here (see XmlBody).</summary>
        public static System.Threading.Tasks.ValueTask<Person?> BindAsync(Microsoft.AspNetCore.Http.HttpContext context)
        {
            return MinimalApi.Xml.XmlSupport.XmlBody.ReadAsync<Person>(context);
        }
    }

    public sealed record Email(string EmailAddress,
                               string Type)
    {
        public Email() : this(string.Empty, string.Empty)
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