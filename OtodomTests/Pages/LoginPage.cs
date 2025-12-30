using Aquality.Selenium.Elements.Interfaces;
using Aquality.Selenium.Forms;
using Aquality.Selenium.Browsers;
using OpenQA.Selenium;
using OtodomTests.Hooks;
using OtodomTests.Interfaces;

namespace OtodomTests.Pages
{
    public class LoginPage : Form, ILoginPage
    {
        private readonly string loginPageUrl = TestData.LoginPageUrl;

        private readonly ITextBox username = ElementFactory.GetTextBox(By.XPath("//input[@id='username' and @name='username']"), "Username");
        private readonly ITextBox password = ElementFactory.GetTextBox(By.XPath("//input[@id='password' and @name='password']"), "Password");
        private readonly IButton loginButton = ElementFactory.GetButton(By.XPath("//button[@id='Login' and @data-testid='login-submit-button']"), "Login button");

        public LoginPage() : base(By.TagName("body"), "Login Page") { }

        public void Open()
        { AqualityServices.Browser.GoTo(loginPageUrl); }

        public void ClosePage()
        { AqualityServices.Browser.Quit(); }

        public void SetUsername(String usernameValue)
        { username.ClearAndType(usernameValue); }

        public void SetPassword(String passwordValue)
        { password.ClearAndType(passwordValue); }

        public void ClickLoginButton()
        { loginButton.Click(); }

    }
}
