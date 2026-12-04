using Microsoft.AspNetCore.Builder;

namespace AspNetCore.Simple.Test.Sdk
{
    public static class UseTestCreatorExtension
    {
        public static void UseTestCreator(this IApplicationBuilder app)
        {
            app.UseMiddleware<TestCreatorMiddleware>();
        }
    }
}