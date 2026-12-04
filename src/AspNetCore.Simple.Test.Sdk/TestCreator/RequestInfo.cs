namespace AspNetCore.Simple.Test.Sdk
{
    internal sealed record RequestInfo(string HttpMethod,
                                       string RelativePath,
                                       string AbsolutePath,
                                       string Body);
}