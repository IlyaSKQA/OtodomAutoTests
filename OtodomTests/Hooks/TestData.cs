using Aquality.Selenium.Core.Configurations;
using Aquality.Selenium.Core.Utilities;

namespace OtodomTests.Hooks
{
    public class TestData
    {
        private static readonly ISettingsFile Settings =
        new JsonSettingsFile("TestData.json");

        public static int MinPrice => Settings.GetValue<int>("MinPrice");
        public static int MaxPrice => Settings.GetValue<int>("MaxPrice");
        public static int MinArea => Settings.GetValue<int>("MinArea");
        public static int MaxArea => Settings.GetValue<int>("MaxArea");
        public static int RoomsCount => Settings.GetValue<int>("RoomsCount");
        public static string CityName => Settings.GetValue<string>("CityName");
        public static string Username => Settings.GetValue<string>("Username");
        public static string Password => Settings.GetValue<string>("Password");
        public static string MainPageUrl => Settings.GetValue<string>("MainPageUrl");
        public static string LoginPageUrl => Settings.GetValue<string>("LoginPageUrl");
        public static string OfferPageUrl => Settings.GetValue<string>("OfferPageUrl");
        public static string ResultsPageUrl => Settings.GetValue<string>("ResultsPageUrl");
    }
}
