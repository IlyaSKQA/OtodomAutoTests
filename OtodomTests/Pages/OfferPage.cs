using Aquality.Selenium.Elements.Interfaces;
using Aquality.Selenium.Forms;
using Aquality.Selenium.Browsers;
using OpenQA.Selenium;

namespace OtodomTests.Pages
{
    public class OfferPage : Form
    {
        private readonly String mainPageUrl = "https://www.otodom.pl/pl/oferta/";

        private readonly ITextBox priceOutput = ElementFactory.GetTextBox(By.XPath("//strong[@data-cy='adPageHeaderPrice']"), "Price Result");
        private readonly ITextBox surfaceOutput = ElementFactory.GetTextBox(By.XPath("(//div[@data-sentry-element='ItemGridContainer'])[1]/div[2]"), "Surface Result");
        private readonly ITextBox roomsOutput = ElementFactory.GetTextBox(By.XPath("(//div[@data-sentry-element='ItemGridContainer'])[2]/div[2]"), "Rooms result");

        public OfferPage() : base(By.TagName("body"), "Offer Page") { }

        public ITextBox getPriceOutput()
        {
            return priceOutput;
        }

        public ITextBox getSurfaceOutput()
        {
            return surfaceOutput;
        }

        public ITextBox getRoomsOutput()
        {
            return roomsOutput;
        }
    }
}
