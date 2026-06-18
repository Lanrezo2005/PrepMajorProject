using Microsoft.Playwright;
using Reqnroll;

namespace PrepMajorProject.Hooks
{
    [Binding]
    public class BaseTest
    {
        //initialize Playwright, browser, and page objects as class members to be used across scenarios
        public static IPlaywright _playwright;
        public static IBrowser browser;
        public static IPage page;
        public static IBrowserContext context;


        [BeforeScenario]
        public async Task SetupAsync()
        {
            //launch Playwright and browser before each scenario
            _playwright = await Playwright.CreateAsync();
            browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false, // Set to true if you want to run tests in headless mode
                SlowMo = 50 // Slow down actions for better visibility during testing
            });
            context = await browser.NewContextAsync();

            page = await context.NewPageAsync();
            await page.WaitForLoadStateAsync(LoadState.NetworkIdle); // Wait for the page to load completely before proceeding with tests
            await page.GotoAsync("https://prepmajor.reteicons.net/");
            

            await page.PauseAsync(); // Pause the test execution to allow for manual interaction or debugging if needed

        }

        [AfterScenario]
        public async Task TeardownAsync()
        {

            //Dispose of Playwright 
            if (_playwright != null)
            {
                _playwright.Dispose();
            }
            // Close the browser 
            if (browser != null)
            {
                await browser.CloseAsync();
            }

            //close page  
            if (page != null)
            {
                await page.CloseAsync();
             }
            //close context













        }
    }
}