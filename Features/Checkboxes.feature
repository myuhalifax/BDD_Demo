Feature: Checkboxes
    In order to control the state of a page
    As a user
    I want to check and uncheck checkboxes

Scenario: Check the first checkbox
    Given I navigate to the herokuapp checkboxes page
    When I check the first checkbox
    Then the first checkbox should be checked

Scenario: Uncheck the second checkbox
    Given I navigate to the herokuapp checkboxes page
    When I uncheck the second checkbox
    Then the second checkbox should not be checked
