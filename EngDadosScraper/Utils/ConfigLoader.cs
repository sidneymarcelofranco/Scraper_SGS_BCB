using Microsoft.Extensions.Configuration;

namespace EngDadosScraper.Utils
{
    public class ConfigLoader
    {
        public IConfigurationRoot Configuration { get; }

        public ConfigLoader()
        {
            Configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false)
                .Build();
        }
    }
}