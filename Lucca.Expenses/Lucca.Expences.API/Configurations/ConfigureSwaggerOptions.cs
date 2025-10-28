using Microsoft.Extensions.Options;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Reflection;

namespace Lucca.Expences.API.Configurations
{
    public class ConfigureSwaggerOptions
        : IConfigureOptions<SwaggerGenOptions>
    {
        public void Configure(SwaggerGenOptions options)
        {
            options.IgnoreObsoleteActions();
            options.IgnoreObsoleteProperties();

            // Get the XML comments file path
            var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);

            // Include XML comments
            options.IncludeXmlComments(xmlPath);

            options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
            {
                Title = "LUCCA EXPENCES API",
                Version = "v1",
                Description = "This is the Lucca Expences API specifications. This API will be used by "
                               + "both web and mobile applications.",
                Contact = new OpenApiContact
                {
                    Name = "Lucca",
                    Email = "test-technique@luccasoftware.com",
                    Url = new Uri("https://www.lucca.fr/")
                }
            });
        }
    }
}
