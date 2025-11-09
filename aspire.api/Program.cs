using Scalar.AspNetCore;

namespace aspire.api
{
    public static class Program
    {
        public async static Task Main(string[] args)
         => await CreateWebApplicationBuilder(args)
                .CreateWebApplication()
                .RunAsync();

        private static WebApplicationBuilder CreateWebApplicationBuilder(string[] args)
        {
            WebApplicationBuilder webApplicationBuilder = WebApplication.CreateBuilder(args);
            {
                webApplicationBuilder.Services.AddControllers();
                webApplicationBuilder.Services.AddOpenApi();
            }
            return webApplicationBuilder;
        }

        private static WebApplication CreateWebApplication(this WebApplicationBuilder webApplicationBuilder)
        {
            WebApplication webApplication = webApplicationBuilder.Build();
            {
                webApplication.UseRouting();
                webApplication.UseHttpsRedirection();
                webApplication.MapControllers();
                webApplication.MapOpenApi();
                webApplication.MapScalarApiReference(options =>
                {
                    options.Theme = ScalarTheme.DeepSpace;
                });
            }
            return webApplication;
        }
    }
}