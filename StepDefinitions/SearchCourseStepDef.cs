using System;
using NUnit.Framework;
using PrepMajorProject.Hooks;
using PrepMajorProject.PageObjects;
using Reqnroll;

namespace PrepMajorProject.StepDefinitions
{
    [Binding]
    public class CoursePageStepDef
    {
        //initialize CoursePage page object to be used in the step definitions
        private readonly SearchCoursePage _searchCoursePage;

        //constructor to inject the CoursePage page object from the base test class

        public CoursePageStepDef()
        {
            _searchCoursePage = new SearchCoursePage(BaseTest.page);
        }

        [Given("I am on the PrepMajor homepage")]
        public async Task GivenIAmOnThePrepMajorHomepage()
        {
            Assert.That(await _searchCoursePage.IsHomepageHeaderVisibleAsync(), Is.True);
        }

        [When("I click on Training button homepage")]
        public async Task WhenIClickOnTrainingButtonHomepage()
        {
            await _searchCoursePage.ClickOnTrainingButtonAsync();
        }

        [When("I am redirected to the Course Grid page")]
        public async Task  WhenIAmRedirectedToTheCourseGridPage()
        {
            await _searchCoursePage.IsCourseGridHeaderVisibleAsync();
        }

        [When("I check Business Analysis under category")]
        public async Task WhenICheckBusinessAnalysisUnderCategory()
        {
            await _searchCoursePage.CourseCheckboxAsync();
        }

        

        [When("I click on the Show results button")]
        public async Task WhenIClickOnTheShowResultsButton()
        {
            await _searchCoursePage.ClickOnShowButtonAsync();
        }

        [When("I click on the Business Analysis Preview Course button")]
        public async Task WhenIClickOnTheBusinessAnalysisPreviewCourseButton()
        {
            await _searchCoursePage.ClickOnBizAnalysisAsync();
        }

        [Then("I should see {string} displayed")]
        public async Task  ThenIShouldSeeDisplayed(string cousrse)
        {
            Assert.That(await _searchCoursePage.IsCoursePageVisibleAsyc(), Is.True, cousrse);
        }

        [When("I click on the search bar on the homepage")]
        public async Task  WhenIClickOnTheSearchBarOnTheHomepage()
        {
            await _searchCoursePage.ClickOnSearchBarAsync();
        }

        [When("I enter course as {string} in the search bar")]
        public async Task WhenIEnterCourseAsInTheSearchBar(string searchcourse)
        {
            await _searchCoursePage.EnterSearchTermAsync(searchcourse);
        }

        [When("I click on search button on the search bar")]
        public async Task WhenIClickOnSearchButtonOnTheSearchBar()
        {
           await _searchCoursePage.ClickOnSearchButtonAsync();
        }

        [When("I click on the Business Analysis Preview Course on the course page")]
        public async Task WhenIClickOnTheBusinessAnalysisPreviewCourseOnTheCoursePage()
        {
            await _searchCoursePage.ClickOnBizSearchBarAsync();
        }

        [When("I scroll & click on the Business Analysis card on the homepage")]
        public async Task  WhenIScrollClickOnTheBusinessAnalysisCardOnTheHomepage()
        {
            await _searchCoursePage.HomepageScrollToElementAsync();
        }

        [When("I hover and click on preview this course")]
        public async Task WhenIHoverAndClickOnPreviewThisCourse()
        {
            await _searchCoursePage.ClickOnPreviewCourseUsingHomepageAsync();
        }


        [Then("I should see {string} is displayed")]
        public async Task ThenIShouldSeeIsDisplayed(string result)
        {
            Assert.That(await _searchCoursePage.IsHomepageBizAnalysisVisibleAsync(), Is.True, result);
        }











    }
}
