Feature: CourseCreation

As a registered Instructor on the Bluesky website
I want to manage my courses effectively through the BlueSky Citadel platform
So that I can create, edit, remove, and publish courses for students to access.


Scenario: Courses Creation via Instructor Dashboard
Given I navigate to the Bluesky Website 
When I click Sign&Login on the homepage
And I validate Sign in on the page
And I enter valid email as "lanrezo2005@gmail.com"
And I enter valid password as "Mofi@2806"
And I click on the Sign in button
And I click on the dropdown on the top right corner of the page
And I select "Add Course" button
And I validate Course Information on the page 
And I enter course name as "Introduction to Programming"
And I validate the course description field is present on the page
And I click on Add New Category button
And I enter category name as "Computer Science"
And I select Parent Category Name as A Certificate in IT
And I click on Add Category button
And I click on Level dropdown and select Beginner
And I upload an image for the course 
And I click on the Create button
Then I should Let build your course displayed 
