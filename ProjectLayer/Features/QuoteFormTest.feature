@feature @regression
Feature: Get a Quote Page Interactive Options
  As a user,
  I want to verify that all interactive options on the "Get a Quote" page work correctly
  So that I can ensure the form behaves as expected and the quote submission process is successful.

  positive scenarios : 
  1. enters and reset button clicked, all data cleared
  2. enters and refresh button clicked, page reloads and data cleared
  3. enters all mandatory fields, submits, quote number stored in Notepad file

  negative scenarios : 
  4. misses mandatory fields, submits, error message displayed
  5. enters required fields with wrong email format
  
@regression @reset @positive
Scenario: Reset Button Clears All Fields
	Given the user is on the "https://skryabin.com/market/quote.html" page
	And entered valid data into all required fields
	When the user clicks the Reset button
	Then all fields should be cleared and the form should return to its initial state

@regression @refresh @positive
Scenario: Refresh Button Reloads the Page and Clears Data
	Given the user is on the "https://skryabin.com/market/quote.html" page
	And entered valid data into all required fields
	When the user clicks the Refresh button
	Then the page should reload fully and any previously entered data is cleared

@regression @submit @positive
Scenario: Submit with All Mandatory Fields Stores Quote Number
	Given the user is on the "https://skryabin.com/market/quote.html" page
	And entered valid data into all required fields and accepted the Privacy Policy
	When the user clicks the Submit button
	Then the quote should be successfully submitted
	And the system should display a Quote Number
	And the Quote Number should be stored in a Notepad file

@regression @submit @negative
Scenario: Error When Mandatory Fields Missing
	Given the user is on the "https://skryabin.com/market/quote.html" page
	And not all mandatory fields are filled
	When the user clicks the Submit button
	Then an error "This field is required." should be displayed
	And the quote should not be submitted

@regression @email @negative
Scenario: Error displayed for invalid email format
	Given the user is on the "https://skryabin.com/market/quote.html" page
	And entered valid data into all required fields except the Email field
	When the user clicks the Submit button
	Then an error "Please enter a valid email address." should be displayed
	And the quote should not be submitted