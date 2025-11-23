Feature: QuoteFormTest

A customer can successfully submit a quote on the Get a Quote page, 
ensuring all required fields are completed, the privacy policy is accepted, 
and a Quote Number is generated and recorded for reference.rt summary of the feature

@tag1
  Scenario: Customer successfully submits a quote and receives a Quote Number
    Given a customer is on the Get a Quote page
    And the customer has filled in all mandatory fields
    And the customer has accepted the Privacy Policy checkbox
    When the customer clicks the Submit button
    Then the quote is successfully submitted
    And the Quote Number is displayed
    And the Quote Number is stored in a Notepad file for record-keeping

