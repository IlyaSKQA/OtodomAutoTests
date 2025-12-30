using Aquality.Selenium.Browsers;
using NLog;
using OpenQA.Selenium.Chrome;
using Reqnroll;

namespace OtodomTests.Hooks
{
    [Binding]
    public sealed class Hooks
    {
        private static readonly Logger Logger = LogManager.GetCurrentClassLogger();

        [BeforeTestRun]
        public static void BeforeTestRun()
        {
            Logger.Info("Starting test run");
        }

        [BeforeScenario]
        public void BeforeScenario()
        {
            var chromeOptions = new ChromeOptions();
            chromeOptions.AddArgument("--start-maximized");
            chromeOptions.AddArgument("--disable-notifications");
            chromeOptions.AddArgument("--disable-popup-blocking");
            chromeOptions.AddArgument("--disable-search-engine-choice-screen");
            chromeOptions.AddArgument("--disable-infobars");
            chromeOptions.AddUserProfilePreference("profile.default_content_setting_values.notifications", 2);
            chromeOptions.AddUserProfilePreference("profile.default_content_setting_values.cookies", 1);
            chromeOptions.AddUserProfilePreference("profile.managed_default_content_settings.cookies", 1);
            chromeOptions.AddUserProfilePreference("profile.default_content_setting_values.popups", 0);
            chromeOptions.AddUserProfilePreference("profile.cookie_controls_mode", 0);

            var driver = new OpenQA.Selenium.Chrome.ChromeDriver(chromeOptions);
            var service = ChromeDriverService.CreateDefaultService();
            AqualityServices.Browser = new Browser(driver, service);
            Logger.Info("Browser started and maximized");
        }

        [AfterScenario]
        public void AfterScenario()
        {
            AqualityServices.Browser.Quit();
            Logger.Info("Browser closed");
        }
    }
}
