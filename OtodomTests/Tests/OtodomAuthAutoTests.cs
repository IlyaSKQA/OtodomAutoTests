using Aquality.Selenium.Elements.Interfaces;
using NUnit.Framework;
using OtodomTests.Hooks;
using OtodomTests.Pages;
using Reqnroll;

namespace OtodomTests.Steps
{
    [Binding]
    public class OtodomAutoTests
    {
        private readonly MainPage mainPage;
        private readonly LoginPage loginPage;

        String username = TestData.Username;
        String password = TestData.Password;

        public OtodomAutoTests(

            MainPage mainPage,
            LoginPage loginPage,
            ResultsPage resultsPage,
            OfferPage offerPage)
        {
            this.mainPage = mainPage;
            this.loginPage = loginPage;
        }

        [Given(@"I open the Otodom MP")]
        public void GivenIOpenTheOtodomMP()
        {
            mainPage.Open();
        }

        [When(@"I opened the Otodom MP")]
        public void WhenIOpenedTheOtodomMP()
        {
            mainPage.GetMainPageURL();
            mainPage.ClickCookiesAccept();
        }

        [Then(@"I see that the Otodom main page is opened")]
        public void ThenISeeThatTheOtodomMainPageIsOpened()
        {
            IButton searsearchButton = mainPage.GetMainPgaeContent();
            Assert.That(searsearchButton.State.IsDisplayed, Is.True);
        }

        [When(@"I click My Account button")]
        public void WhenIclickMyAccountButton()
        {
            mainPage.ClickMyAccountBtn();

        }

        [When(@"I login")]
        public void WhenIlogin()
        {
            loginPage.SetUsername(username);
            loginPage.SetPassword(password);
            loginPage.ClickLoginButton();
        }

        [Then(@"I see that I am logged in")]
        public void ThenISeeThatIAmLoggedIn()
        {
            mainPage.ClickMyAccDropdown();
            ITextBox myProfile = mainPage.GetMyProfile();
            Assert.That(myProfile.State.IsDisplayed, Is.True);
            IButton searsearchButton = mainPage.GetMainPgaeContent();
            Assert.That(searsearchButton.State.IsDisplayed, Is.True);
        }
    }
}
