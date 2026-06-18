using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrepMajorProject.PageObjects
{
    public  class SearchCoursePage
    {
        //initialize ipage
        private readonly IPage _page;

        //constructor to inject the page object from the base test class
        public SearchCoursePage(IPage page)
        {
            _page = page;
        }


        //Locators
        public  ILocator HomepageHeader => _page.Locator("img[alt='crcblueskycitadel logo']");
        public ILocator TrainingButton => _page.Locator(":text-is('Training')");
        public ILocator CourseGridHeader => _page.GetByText("Courses Grid");
        public ILocator Checkbox => _page.Locator("//input[@value='116']");
        
        public ILocator ShowResultsButton => _page.Locator("//input[@value='Show Results']");
        public ILocator BizAnalysisCategory => _page.Locator("body > div:nth-child(1) > div:nth-child(2) > div:nth-child(1) > div:nth-child(1) > section:nth-child(1) > div:nth-child(1) > div:nth-child(1) > div:nth-child(1) > div:nth-child(1) > div:nth-child(1) > div:nth-child(1) > div:nth-child(1) > div:nth-child(2) > div:nth-child(2) > div:nth-child(2) > div:nth-child(1) > div:nth-child(1) > div:nth-child(2) > span:nth-child(1)");
       
        public ILocator BizPreviewCourse => _page.Locator("body > div:nth-child(1) > div:nth-child(2) > div:nth-child(1) > div:nth-child(1) > section:nth-child(1) > div:nth-child(1) > div:nth-child(1) > div:nth-child(1) > div:nth-child(1) > div:nth-child(1) > div:nth-child(1) > div:nth-child(1) > div:nth-child(2) > div:nth-child(2) > div:nth-child(2) > div:nth-child(1) > div:nth-child(2) > div:nth-child(5) > a:nth-child(1) > span:nth-child(1)");
        public ILocator BizAnalysisSearchBar => _page.Locator("div[class='stm_lms_courses__grid stm_lms_courses__grid_3 stm_lms_courses__grid_right archive_grid stm_lms_courses__grid_found_3'] div:nth-child(1) div:nth-child(1) div:nth-child(2) div:nth-child(1) div:nth-child(1)");

        public ILocator BizAnalysisHomepage => _page.Locator("//div[contains(@class,'ms_lms_courses_card card-style-4')]//a[contains(text(),'Business Analysis')]");
        public ILocator PreviewCourseUsingBar => _page.Locator("//a[@title='Business Analysis']");
        public ILocator VerifyCoursePage => _page.Locator("//h1[normalize-space()='Business Analysis']");
        public ILocator SearchBar  => _page.Locator("//a[@class='ms_lms_course_search_box__popup_button']");
        public ILocator SearchBarButton => _page.Locator("//a[@class='ms_lms_course_search_box__search_input_button']");
        public ILocator SearchTextFieldInput => _page.Locator("[name='search']");
        public ILocator ValidateCoursepage => _page.Locator("//div[@class='masterstudy-single-course-modern__heading']");
        public ILocator HomepageBizcourse  => _page.Locator("//img[@class=' ls-is-cached lazyloaded']");
        public ILocator PreviewwithHomepage => _page.GetByText("Preview this course", new() { Exact= true });

        
        
        //methods

        public async Task<bool> IsHomepageHeaderVisibleAsync()
        {
            return await HomepageHeader.IsVisibleAsync();
        }


        public async Task ClickOnTrainingButtonAsync()
        {
            await TrainingButton.ClickAsync();
        }

       public async Task<bool> IsCourseGridHeaderVisibleAsync()
        {
            return await CourseGridHeader.IsVisibleAsync();
        }

     
        public async Task CourseCheckboxAsync ()
        {
            await Checkbox.CheckAsync();
        }

        public async Task ClickOnShowButtonAsync()
        {
            await ShowResultsButton.ClickAsync();
        }

      

        public async Task ClickOnBizSearchBarAsync()
        {
           await BizAnalysisSearchBar.HoverAsync();//hovering over the course banner to make the preview button visible
           await PreviewCourseUsingBar.WaitForAsync ();//waiting for the preview button to be visible before clicking on it to avoid any timing issues in the test execution
           await PreviewCourseUsingBar.ClickAsync();//clicking on the preview button to navigate to the course details page
        }

        public async Task ClickOnBizAnalysisAsync()
        {
            await BizAnalysisCategory.HoverAsync();//hovering over the course banner to make the preview button visible
            await BizPreviewCourse.WaitForAsync();//waiting for the preview button to be visible before clicking on it to avoid any timing issues in the test execution
            await BizPreviewCourse.ClickAsync();//clicking on the preview button to navigate to the course details page
        }


        public async Task <bool> IsCoursePageVisibleAsyc()
        {
            return await VerifyCoursePage.IsVisibleAsync();
        }



        public async Task ClickOnSearchBarAsync()
        {
            await SearchBar.ClickAsync();
        }

        public async Task EnterSearchTermAsync(string searchcourse)
        {
            await SearchTextFieldInput.FillAsync(searchcourse);
           
        }

        public async Task ClickOnSearchButtonAsync()
        {
                await SearchBarButton.ClickAsync();
        }


        public async Task HomepageScrollToElementAsync()
        {
            await BizAnalysisHomepage.ScrollIntoViewIfNeededAsync();
            await BizAnalysisHomepage.ClickAsync();
        }

        public async Task ClickOnPreviewCourseUsingHomepageAsync()
        {
            await HomepageBizcourse.HoverAsync();
            await PreviewwithHomepage.WaitForAsync();
            await PreviewwithHomepage.ClickAsync();
        }

        public async Task<bool> IsHomepageBizAnalysisVisibleAsync() 
       {
       return await ValidateCoursepage.IsVisibleAsync();

       }










    }
}
