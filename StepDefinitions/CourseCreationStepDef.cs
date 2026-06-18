using System;
using System.Threading.Tasks;
using Microsoft.Playwright;
using NUnit.Framework;
using PrepMajorProject.Hooks;
using PrepMajorProject.PageObjects;
using Reqnroll;

namespace PrepMajorProject.StepDefinitions
{
    [Binding]
    public class CourseCreationStepDef
    {
        //initialize CourseCre page object to be used in the step definitions
        private readonly CourseCreationPage courseCreationPage;
        //constructor to inject the CourseCre page object from the base test class
        public CourseCreationStepDef()
        {
            courseCreationPage = new CourseCreationPage(BaseTest.page);
        }

        [Given("I navigate to the Bluesky Website")]
        public async Task GivenINavigateToTheBlueskyWebsite()
        {

            Assert.That(await courseCreationPage.IsWebHeaderLogoVisibleAsync(), Is.True);

        }

        [When("I click Sign&Login on the homepage")]
        public async Task WhenIClickSignLoginOnTheHomepage()
        {
            await courseCreationPage.ClickSignLoginButtonAsync();
        }

        [When("I validate Sign in on the page")]
        public async Task WhenIValidateSignInOnThePage()
        {
            Assert.That(await courseCreationPage.IsValidateSignInVisibleAsync(), Is.True);
        }

        [When("I enter valid email as {string}")]
        public async Task WhenIEnterValidEmailAs(string email)
        {
            await courseCreationPage.EnterEmailAddress(email);
        }

        [When("I enter valid password as {string}")]
        public async Task WhenIEnterValidPasswordAs(string passord)
        {
            await courseCreationPage.EnterPassword(passord);
        }

        [When("I click on the Sign in button")]
        public async Task WhenIClickOnTheSignInButton()
        {
            await courseCreationPage.ClickSignInButtonAsync();
        }

        [When("I click on the dropdown on the top right corner of the page")]
        public async Task WhenIClickOnTheDropdownOnTheTopRightCornerOfThePage()
        {
            await courseCreationPage.ClickDropdownAsync();
        }

        [When("I select {string} button")]
        public async Task WhenISelectButton(string option)
        {
           await courseCreationPage.SelectDropddownOptionAsync(option);
         
        }

        [When("I validate Course Information on the page")]
        public async Task WhenIValidateCourseInformationOnThePage()
        {
            Assert.That(await courseCreationPage.IsValidateCourseInfoVisibleAsync(), Is.True);
        }

        [When("I enter course name as {string}")]
        public async Task WhenIEnterCourseNameAs(string coursename)
        {
            await courseCreationPage.EnterCourseNameAsync(coursename);
        }

        [When("I validate the course description field is present on the page")]
        public async Task WhenIValidateTheCourseDescriptionFieldIsPresentOnThePage()
        {
            await courseCreationPage.IsCourseNameFilledAsync();
        }

        [When("I click on Add New Category button")]
        public async Task WhenIClickOnAddNewCategoryButton()
        {
           await courseCreationPage.ClickAddNewCategory();
        }

        [When("I enter category name as {string}")]
        public async Task WhenIEnterCategoryNameAs(string categoryname)
        {
           await courseCreationPage.EnterCategoryNameAsync(categoryname);
        }

        [When("I select Parent Category Name as A Certificate in IT")]
        public async Task WhenISelectParentCategoryNameAsACertificateInIT()
        {
          await courseCreationPage.SelectParentCategoryAsync();
        }


        [When("I click on Add Category button")]
        public async Task WhenIClickOnAddCategoryButton()
        {
            await courseCreationPage.ClickAddACategoryAsync();
        }

        

        [When("I click on Level dropdown and select Beginner")]
        public async Task WhenIClickOnLevelDropdownAndSelectBeginner()
        {
            await courseCreationPage.ClickSelectLevelAsync();
        }


        [When("I upload an image for the course")]
        public async Task WhenIUploadAnImageForTheCourse()
        {
           
        }

        [When("I click on the Create button")]
        public async Task WhenIClickOnTheCreateButton()
        {
            await courseCreationPage.ClickOnCreateButtonAsync();
        }

        [Then("I should Let build your course displayed")]
        public async Task ThenIShouldLetBuildYourCourseDisplayed()
        {
            Assert.That(await courseCreationPage.IsResultPageVisibleAsync(), Is.True);
        }


    }
}
