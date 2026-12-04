namespace AspNetCore.Simple.Test.Sdk
{
    internal interface ISpecificTestCreator
    {
        bool CanCreateTestFor(RequestInfo requestInfo,
                              ResponseInfoUltra responseInfo);

        string CreateTestFor(RequestInfo requestInfo,
                             ResponseInfoUltra responseInfo);
    }
}