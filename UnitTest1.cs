using Microsoft.Playwright;
using System.Security.Cryptography.X509Certificates;

namespace PlayWright_Automation
{
    public class Tests
    {
        IPage page;
        IPlaywright playwright;

        [Test]
        public async Task ValidLogin()
        {
            //Browseer Initialization (Like Selenium Driver)
            playwright = await Playwright.CreateAsync();
            //Brrowser Window instance (Like Selenium Driver Instance)
            var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false
            });
            //New Page instance of Browser
            page = await browser.NewPageAsync();
            //Go to URL
            await page.GotoAsync("https://www.saucedemo.com/");

            //Enter username and password and click on login button
            await page.FillAsync("#user-name", "standard_user");
            await page.FillAsync("#password", "secret_sauce");
            await page.ClickAsync("#login-button");
            //Assertion 
            Assert.That(await page.InnerTextAsync("//span[@class='title']"), Is.EqualTo("Products"));
        }
        [Test]
        public async Task InvalidLogin()
        {
            //Browseer Initialization (Like Selenium Driver)
            playwright = await Playwright.CreateAsync();
            //Brrowser Window instance (Like Selenium Driver Instance)
            var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false
            });
            //New Page instance of Browser
            page = await browser.NewPageAsync();
            //Go to URL
            await page.GotoAsync("https://www.saucedemo.com/");
            //Enter username and password and click on login button
            await page.FillAsync("#user-name", "standard_user");
            await page.FillAsync("#password", "secret_sauce123");
            await page.ClickAsync("#login-button");
            //Assertion 
            Assert.That(await page.InnerTextAsync("//h3[@data-test='error']"), Is.EqualTo("Epic sadface: Username and password do not match any user in this service"));
        }
        [Test]
        public async Task AddToCart()
        {
            //Browseer Initialization (Like Selenium Driver)
            playwright = await Playwright.CreateAsync();
            //Brrowser Window instance (Like Selenium Driver Instance)
            var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false
            });
            //New Page instance of Browser
            page = await browser.NewPageAsync();
            //Go to URL
            await page.GotoAsync("https://www.saucedemo.com/");
            //Enter username and password and click on login button
            await page.FillAsync("#user-name", "standard_user");
            await page.FillAsync("#password", "secret_sauce");
            await page.ClickAsync("#login-button");
            //Click on Add to Cart button of first product
            await page.ClickAsync("//button[@id='add-to-cart-sauce-labs-backpack']");
            //Assertion 
            Assert.That(await page.InnerTextAsync("//span[@class='shopping_cart_badge']"), Is.EqualTo("1"));
        }

        [Test]
        public async Task FirstNameError()
        {
            //Browseer Initialization (Like Selenium Driver)
            playwright = await Playwright.CreateAsync();
            //Brrowser Window instance (Like Selenium Driver Instance)
            var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false
            });
            //New Page instance of Browser
            page = await browser.NewPageAsync();
            //Go to URL
            await page.GotoAsync("https://www.saucedemo.com/");
            //Enter username and password and click on login button
            await page.FillAsync("#user-name", "standard_user");
            await page.FillAsync("#password", "secret_sauce");
            await page.ClickAsync("#login-button");
            //Click on Add to Cart button of first product
            await page.ClickAsync("//button[@id='add-to-cart-sauce-labs-backpack']");
            //Assertion 
            Assert.That(await page.InnerTextAsync("//span[@class='shopping_cart_badge']"), Is.EqualTo("1"));

            //Click on cart icon
            await page.ClickAsync(".shopping_cart_link");

            //Verify product is present in cart
            var productName = await page.InnerTextAsync("//div[@class='inventory_item_name']");
            Assert.That(productName, Is.EqualTo("Sauce Labs Backpack"));

            //Click checkout
            await page.ClickAsync("#checkout");

            //Leave first name empty to trigger error
            await page.FillAsync("#last-name", "Maaz");
            await page.FillAsync("#postal-code", "12345");

            //Click continue
            await page.ClickAsync("#continue");

            //Verify error message
            var errorMessage = await page.InnerTextAsync("//h3[@data-test='error']");
            Assert.That(errorMessage, Is.EqualTo("Error: First Name is required"));
        }
        [Test]
        public async Task OrderPlacement()
        {
            // Browser Initialization
            playwright = await Playwright.CreateAsync();
            var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false
            });

            page = await browser.NewPageAsync();

            // Go to website
            await page.GotoAsync("https://www.saucedemo.com/");

            // Login
            await page.FillAsync("#user-name", "standard_user");
            await page.FillAsync("#password", "secret_sauce");
            await page.ClickAsync("#login-button");

            // Add product to cart
            await page.ClickAsync("#add-to-cart-sauce-labs-backpack");

            // Verify cart badge
            Assert.That(await page.InnerTextAsync(".shopping_cart_badge"), Is.EqualTo("1"));

            // Open cart
            await page.ClickAsync(".shopping_cart_link");

            // Verify product name
            var productName = await page.InnerTextAsync(".inventory_item_name");
            Assert.That(productName, Is.EqualTo("Sauce Labs Backpack"));

            // Checkout
            await page.ClickAsync("#checkout");

            // Enter shipment details
            await page.FillAsync("#first-name", "Maaz");
            await page.FillAsync("#last-name", "Imtiaz");
            await page.FillAsync("#postal-code", "12345");

            // Continue
            await page.ClickAsync("#continue");

            // Finish order
            await page.ClickAsync("#finish");

            // Verify order confirmation
            var confirmationText = await page.InnerTextAsync(".complete-header");
            Assert.That(confirmationText, Is.EqualTo("Thank you for your order!"));
        }
    }
}
