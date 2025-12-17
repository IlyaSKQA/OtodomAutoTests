using Aquality.Selenium.Elements.Interfaces;
using Aquality.Selenium.Forms;
using Aquality.Selenium.Browsers;
using OpenQA.Selenium;

namespace OtodomTests.Pages
{
    public class MainPage : Form
    {
        private readonly String mainPageUrl = "https://www.otodom.pl/";

        private readonly IButton searchButton = ElementFactory.GetButton(By.XPath("//*[@id='search-form-submit']"), "Search Button");
        private readonly IButton myAccountButton = ElementFactory.GetButton(By.XPath("//div[@data-sentry-element='NexusNavUserMenuWrapper']//button[@data-cy='navbar-my-account-button']"), "My Account");

        private readonly ITextBox username = ElementFactory.GetTextBox(By.XPath("//input[@id='username' and @name='username']"), "Username");
        private readonly ITextBox password = ElementFactory.GetTextBox(By.XPath("//input[@id='password' and @name='password']"), "Password");
        private readonly IButton loginButton = ElementFactory.GetButton(By.XPath("//button[@id='Login' and @data-testid='login-submit-button']\r\n"), "Login button");
        private readonly IButton myAccDropdown = ElementFactory.GetButton(By.XPath("//div[@data-sentry-element='Container' and @data-sentry-component='UserMenuItem']//a[@data-cy='desktop-nav-user-menu.username']"), "My Account Dropdown");

        private readonly ITextBox myProfile = ElementFactory.GetTextBox(By.XPath("//ul[@role='menu']//span[text()='ilya.suhaka@kaseya.com']"), "My Profile");

        private readonly IButton apartmentsDropdown = ElementFactory.GetButton(By.XPath("//div[contains(@class,'n-referenceinput-suffix-wrapper')]/button[.//span[text()='Otwórz']]"), "Apartments Dropdown");
        private readonly IButton apartmentsChoose = ElementFactory.GetButton(By.XPath("//div[@role='listbox']//div[@role='option' and @aria-checked='true' and @aria-label='Mieszkania']"), "Choose Apartments");

        private readonly IButton transactionsDropdown = ElementFactory.GetButton(By.XPath("//div[input[@aria-label='Typ transakcji']]//button[.//span[text()='Otwórz']]"), "Transactions Dropdown");
        private readonly IButton transactionsChoose = ElementFactory.GetButton(By.XPath("//div[@id='transaction-dropdown-controls']//div[@role='option' and @aria-label='Na wynajem']"), "Choose Transactions");

        private readonly ITextBox cityField = ElementFactory.GetTextBox(By.XPath("//div[@aria-haspopup='true']//input[@data-cy='search.form.location.button']"), "City Field");
        private readonly IButton localizationDropdown = ElementFactory.GetButton(By.XPath("//div[@id='choose-from-list']//div[@class='e4bww6h2 css-qjvxxu']"), "Localization Dropdown");
        private readonly IButton mazowieckieWojewodstwo = ElementFactory.GetButton(By.XPath("//p[text()='mazowieckie']/ancestor::div[contains(@class,'e4bww6h2')]"), "Choose Mazowieckie Wojewodstwo");
        private readonly IButton warszawPickingUp = ElementFactory.GetButton(By.XPath("//p[text()='Warszawa']"), "Picking Up Warszawa");
        private readonly IButton confirmChosenCity = ElementFactory.GetButton(By.XPath("//p[@data-cy='location.listview.parent.item' and text()='Warszawa - cały obszar']"), "Confirm Chosen City");

        private readonly ITextBox priceMinField = ElementFactory.GetTextBox(By.XPath("//input[@id='priceMin']"), "Price Min Field");
        private readonly ITextBox priceMaxField = ElementFactory.GetTextBox(By.XPath("//input[@id='priceMax']"), "Price Max Field");

        private readonly IButton modalClose = ElementFactory.GetButton(By.XPath("//button[@aria-label='Close']"), "Modal Close Button");
        private readonly ITextBox searchingResult = ElementFactory.GetTextBox(By.XPath("//h1[@data-cy='search-listing.heading']"), "Searching Result Header");

        private readonly ITextBox surfaceMinField = ElementFactory.GetTextBox(By.XPath("//input[@id='areaMin']"), "Surface Min Field");
        private readonly ITextBox surfaceMaxField = ElementFactory.GetTextBox(By.XPath("//input[@id='areaMax']"), "Surface Max Field");

        private readonly IButton offerPickingUp = ElementFactory.GetButton(By.XPath("(//div[@data-sentry-element='ContentContainer'])[1]"), "Picking Up Offer");

        private readonly ITextBox priceResult = ElementFactory.GetTextBox(By.XPath("(//article//span[@data-sentry-element='MainPrice'])[1]"), "Price Result");

        private readonly ITextBox apartSize = ElementFactory.GetTextBox(By.XPath("(//dd[.//span[contains(normalize-space(), 'm²')]]/span)[1]"), "Apartment Size");
        private readonly IButton roomsCount = ElementFactory.GetButton(By.XPath("//label[@for='list-item-TWO']"), "Rooms Count");

        private readonly ITextBox priceOutput = ElementFactory.GetTextBox(By.XPath("//strong[@data-cy='adPageHeaderPrice']"), "Price Result");
        private readonly ITextBox surfaceOutput = ElementFactory.GetTextBox(By.XPath("(//div[@class='css-1okys8k e178zspo0'])[2]"), "Surface Result");
        private readonly ITextBox roomsOutput = ElementFactory.GetTextBox(By.XPath("(//div[@class='css-1okys8k e178zspo0'])[4]"), "Rooms result");

        private readonly IButton distanceDropdown = ElementFactory.GetButton(By.XPath("//input[@id='null-distanceradius-dropdown']/following-sibling::div//button[@class='n-referenceinput-button']"), "Distance Dropdown");

        private readonly IButton distanceChoose = ElementFactory.GetButton(By.XPath("//div[@role='option' and @aria-label='+ 5 km']/span[@role='presentation']"), "Choose Distance");

        private readonly IButton apartmentsSearchButton = ElementFactory.GetButton(By.XPath("//button[@id='search-form-submit']"), "Apartments Search Button");

        private readonly IButton cookiesAcceptButton = ElementFactory.GetButton(By.XPath("//button[@id='onetrust-accept-btn-handler']"), "Accept Cookies Button");

        public MainPage() : base(By.TagName("body"), "Main Page") { }

        public String getMainPageURL()
        {
            return mainPageUrl;
        }

        public void clickCookiesAccept()
        {
            cookiesAcceptButton.Click();
            AqualityServices.Browser.WaitForPageToLoad();
        }

        public IButton getSearchBtn()
        {
            return searchButton;
        }
        public void clickMyAccountBtn()
        {
            myAccountButton.Click();
            AqualityServices.Browser.WaitForPageToLoad();
        }

        public void setUsername(String usernameValue)
        {
            username.ClearAndType(usernameValue);
        }

        public void setPassword(String passwordValue)
        {
            password.ClearAndType(passwordValue);
        }

        public void clickLoginButton()
        {
            loginButton.Click();
        }

        public void clickMyAccDropdown()
        {
            myAccDropdown.Click();
        }

        public ITextBox getMyProfile()
        {
            return myProfile;
        }

        public ITextBox getSearchingResult()
        {
            return searchingResult;
        }

        public void clickApartmentsDropdown()
        {
            apartmentsDropdown.Click();
        }

        public void clickChooseApartments()
        {
            apartmentsChoose.Click();
        }

        public void clickTransactionsDropdown()
        {
            transactionsDropdown.Click();
        }

        public void clickChooseTransactions()
        {
            transactionsChoose.Click();
        }

        public void clickCityField()
        {
            cityField.Click();
            AqualityServices.Browser.WaitForPageToLoad();
        }

        public void clickLocalizationDropdown()
        {
            localizationDropdown.Click();
        }

        public void clickMazowieckieWojewodstwo()
        {
            mazowieckieWojewodstwo.Click();
        }

        public void clickWarszawPickingUp()
        {
            warszawPickingUp.Click();
        }

        public void clickConfirmChosenCity()
        {
            confirmChosenCity.Click();
        }

        public ITextBox getApartSizes()
        {
            return apartSize;
        }

        public void clickModalClose()
        {
            modalClose.Click();
        }

        public void clickDistanceDropdown()
        {
            distanceDropdown.Click();
        }

        public void clickChooseDistance()
        {
            distanceChoose.Click();
        }

        public void setPriceMinField(String priceMinFieldValue)
        {
            priceMinField.ClearAndType(priceMinFieldValue);
            AqualityServices.Browser.WaitForPageToLoad();
        }

        public void clearPriceMinField()
        {
            priceMinField.Clear();
            AqualityServices.Browser.WaitForPageToLoad();
        }

        public void clickPriceMinField()
        {
            priceMinField.Click();
            AqualityServices.Browser.WaitForPageToLoad();
        }

        public void setPriceMaxField(String priceMaxFieldValue)
        {
            priceMaxField.ClearAndType(priceMaxFieldValue);
            AqualityServices.Browser.WaitForPageToLoad();
        }

        public void clearPriceMaxField()
        {
            priceMaxField.Clear();
            AqualityServices.Browser.WaitForPageToLoad();
        }

        public void setSurfaceMaxField(String surfaceMaxFieldValue)
        {
            surfaceMaxField.ClearAndType(surfaceMaxFieldValue);
            AqualityServices.Browser.WaitForPageToLoad();
        }

        public void setSurfaceMinField(String surfaceMinFieldValue)
        {
            surfaceMinField.ClearAndType(surfaceMinFieldValue);
            AqualityServices.Browser.WaitForPageToLoad();
        }

        public void clickRoomsCount()
        {
            roomsCount.Click();
            AqualityServices.Browser.WaitForPageToLoad();
        }

        public void clickOfferPickingUp()
        {
            offerPickingUp.Click();
            AqualityServices.Browser.WaitForPageToLoad();
        }

        public ITextBox getPriceResult()
        {
            return priceResult;
        }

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

        public void clickApartmentsSearchButton()
        {
            apartmentsSearchButton.Click();
            AqualityServices.Browser.WaitForPageToLoad();
        }
    }
}
