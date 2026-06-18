using Microsoft.Playwright;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace PrepMajorProject.PageObjects
{
    public class CourseCreationPage
    {
        //initialize ipage 
        private readonly IPage _page;

        //constructor to inject the page object from the base test class
        public CourseCreationPage(IPage page)
        {
            _page = page;
        }

        //locators for the elements on the page that will be interacted with in the step definitions
        public ILocator WebHeaderLogo => _page.Locator("//img[@alt='crcblueskycitadel logo']");
        public ILocator SignLoginButton => _page.Locator(":text('SIGN UP/LOGIN')");
        public ILocator ValidateSignIn  =>_page.Locator("//span[@class='masterstudy-authorization__header-title']");
        public ILocator EmailAddress => _page.Locator("[name='user_login']");
        public ILocator Password => _page.Locator("//input[@name='user_password']");
        public ILocator SignInButton => _page.Locator("//a[@data-id='masterstudy-authorization-login-button']");
        public ILocator DropdownButton => _page.Locator("button:visible");
        public ILocator DropdownList => _page.Locator("div[class='dropdown open'] div[class='masterstudy-dropdown-menu__main-column'] ul[class='masterstudy-dropdown-menu__list']");
        public ILocator ValidateCourseInfo=> _page.GetByText("Course information");
        public ILocator CourseName => _page.Locator("[name='title']");
        public ILocator CourseDescription => _page.Locator("//input[@id='field-:r1:']");
        public ILocator AddNewCategory => _page.Locator("//button[@class='chakra-button chakra-1mzzlpk']");
        public ILocator CategoryName => _page.Locator("//input[@id='field-:rk:']");
        public ILocator ParentCategory => _page.Locator("//div[@id='chakra-modal--body-:r4:']//div[@class='chakra-9iwtim']");
        public ILocator ParentCategoryList => _page.Locator("//div[@class='chakra-1b87dcs-singleValue']");
        public ILocator AddACategory => _page.GetByText("Add a category");
        public ILocator LevelDropdown=> _page.Locator("//div[@class='chakra-1ljw22h-control']//div[@class='chakra-oy01ge']");
        private ILocator LevelDropdownList => _page.Locator("//div[@class='chakra-1ljw22h-control']//div[@class='chakra-9iwtim']");
        private ILocator UploadImage => _page.GetByText("Upload an image");
        private ILocator UploadButton => _page.Locator("//button[@id='tabs-:rs:--tab-1']");
        private ILocator BrowseButton => _page.Locator("//button[normalize-space()='Browse files']");
        public ILocator CreateButton => _page.GetByText("Create");
        public ILocator ResultPage   => _page.Locator("//p[@class='chakra-text chakra-1mq3n16']");

        // _page.Locator("ul.masterstudy-dropdown-menu__list").Locator("li").Nth(2);

        

            
        //Methods to perform actions on the page can be added here, such as clicking buttons, entering text, etc. These methods will be called in the step definitions to interact with the page elements. For example:
        public async Task <bool> IsWebHeaderLogoVisibleAsync()
        {
            return await WebHeaderLogo.IsVisibleAsync();
        }

        public async Task ClickSignLoginButtonAsync()
        {
            await SignLoginButton.ClickAsync();
        }

        public async Task<bool>IsValidateSignInVisibleAsync()
        {
            return await ValidateSignIn.IsVisibleAsync();
        }

        public async Task EnterEmailAddress(string email) 
        {
         await EmailAddress.FillAsync(email);
        
        }

        public async Task EnterPassword(string passord) 
        {
            await Password.FillAsync(passord);
        }


        public async Task ClickSignInButtonAsync() 
        {
            await SignInButton.ClickAsync();
        }

        public async Task ClickDropdownAsync() 
        {
            await DropdownButton.ClickAsync();
        }

        public async Task SelectDropddownOptionAsync(string option)
        {
            int count = await DropdownList.CountAsync();

            for (int i = 0; i < count; i++)
            {
                var element = DropdownList.Nth(i);
                var text = await element.InnerTextAsync();
                if (text.Contains(option.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    //await element.ScrollIntoViewIfNeededAsync();
                    await element.ClickAsync();
                    break;
                }
            }



        }

        public async Task<bool> IsValidateCourseInfoVisibleAsync() 
        {
            return await ValidateCourseInfo.IsVisibleAsync();
        }

        public async Task EnterCourseNameAsync(string coursename) 
        {
            await CourseName.FillAsync(coursename);
        }

        public async Task<bool>IsCourseNameFilledAsync() 
        {
            return await CourseDescription.InputValueAsync() != string.Empty;
        }

        public async Task ClickAddNewCategory() 
        {
          await AddNewCategory.ClickAsync();

        }

        public async Task EnterCategoryNameAsync(string categoryname) 
        {
            await CategoryName.FillAsync(categoryname);
        }

        //public async Task ClickParentCategory() 
        //{
         
        // await ParentCategory.ClickAsync();

        // await ParentCategoryList.ClickAsync(); 

        //}
        public async Task SelectParentCategoryAsync() 
        {
           await ParentCategory.ClickAsync();
           await ParentCategoryList.ClickAsync();

        }

        public async Task ClickAddACategoryAsync() 
        {
            await AddACategory.ClickAsync();
        }

        public async Task ClickSelectLevelAsync() 
        {
            await LevelDropdown.ClickAsync();
            await LevelDropdownList.ClickAsync();
        }

        //public async Task ClickUploadImageAsync()
        //{
        //    await UploadImage.ClickAsync();
        //    await UploadButton.ClickAsync();
        //    await BrowseButton.ClickAsync();
        //    await _page.SetInputFilesAsync(@"C:\Users\lanre\OneDrive\Pictures\133959512166096460.jpg");
        //}

        public async Task ClickOnCreateButtonAsync() 
        {
        
            await CreateButton.ClickAsync();

        }

        public async Task<bool> IsResultPageVisibleAsync() 
        {
            return await ResultPage.IsVisibleAsync();
        }




















    }
}
