using Aquality.Selenium.Elements.Interfaces;
using Aquality.Selenium.Forms;
using Aquality.Selenium.Browsers;
using OpenQA.Selenium;
using OtodomTests.Hooks;
using OtodomTests.Interfaces;

namespace OtodomTests.Pages
{
    public class OfferPage : Form, IOfferPage
    {
        private readonly string offerPageUrl = TestData.OfferPageUrl;

        private readonly ITextBox priceOutput = ElementFactory.GetTextBox(By.XPath("//strong[@data-cy='adPageHeaderPrice']"), "Price Result");
        private readonly ITextBox surfaceOutput = ElementFactory.GetTextBox(By.XPath("(//div[@data-sentry-element='ItemGridContainer'])[1]/div[2]"), "Surface Result");
        private readonly ITextBox roomsOutput = ElementFactory.GetTextBox(By.XPath("(//div[@data-sentry-element='ItemGridContainer'])[2]/div[2]"), "Rooms result");

        public OfferPage() : base(By.TagName("body"), "Offer Page") { }
        public void Open()
        { AqualityServices.Browser.GoTo(offerPageUrl); }

        public void ClosePage()
        { AqualityServices.Browser.Quit(); }
        public ITextBox GetPriceOutput()
        {
            return priceOutput;
        }

        public ITextBox GetSurfaceOutput()
        {
            return surfaceOutput;
        }

        public ITextBox GetRoomsOutput()
        {
            return roomsOutput;
        }
    }
}
