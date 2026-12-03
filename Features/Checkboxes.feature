Feature: Checkboxes
    In order to control the state of a page
    As a user
    I want to check and uncheck checkboxes

Background:
    Given I navigate to the herokuapp checkboxes page

Scenario: Check the first checkbox
    When I check the first checkbox
    Then the first checkbox should be checked

Scenario: Uncheck the second checkbox
    When I uncheck the second checkbox
    Then the second checkbox should not be checked
