Feature: Search Course

As a Student on the BlueSky Citadel website
I want to view the Business Analysis course  
So that I can see the course details.

Scenario: Search Course using  Category
Given I am on the PrepMajor homepage
When I click on Training button homepage
And I am redirected to the Course Grid page
And I check Business Analysis under category
And I click on the Show results button
And I click on the Business Analysis Preview Course button
Then I should see "Business Analysis" displayed 

Scenario: Search Course using Bar
Given I am on the PrepMajor homepage
When I click on the search bar on the homepage
And I enter course as "Business Analysis" in the search bar
And I click on search button on the search bar
And I click on the Business Analysis Preview Course on the course page
Then I should see "Certificate in Business Analysis" displayed 

Scenario: Search course using Homepage
Given I am on the PrepMajor homepage
When I scroll & click on the Business Analysis card on the homepage
And I hover and click on preview this course
Then I should see "Business Analysis" is displayed 