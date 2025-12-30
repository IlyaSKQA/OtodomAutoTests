using Microsoft.Extensions.Configuration;


namespace OtodomTests.Hooks
{
    class DataConfigurations
    {
        private static IConfigurationRoot _configuration;

        static DataConfigurations()
        {
            _configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();
        }

        public static TestData GetTestData()
        { return _configuration.GetSection("AppSettings").Get<TestData>() ?? throw new InvalidOperationException("AppSettings section is missing or invalid in the configuration."); }
    }
}
