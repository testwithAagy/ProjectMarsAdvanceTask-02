Feature: Profile Description
  As a logged-in user
  I want to edit my profile description
  So that I can update the information displayed on my profile

  @Description @Positive
  Scenario: Save description with valid input
    Given I am on my Profile page
    When I update my description using "AddValidDescription.json"
    Then I should see the description saved success message

  @Description @MaxLength
  Scenario: Maximum character limit validation
  Given I am on my Profile page
  When I update my description using "AddMaxLengthDescription.json"
  Then I should see the description saved success message

  @Description @Negative @Empty
Scenario: Empty description save attempt
  Given I am on my Profile page
  When I update my description using "AddEmptyDescription.json"
  Then I should see the description validation error message

   @Description @ExceedLimit
  Scenario: Exceed character limit
  Given I am on my Profile page
  When I update my description using "ExceedMaxDescription.json"
 Then I should be prevented from entering more than the maximum characters

 @Description @SpecialCharacters
Scenario: Enter description with special characters
  Given I am on my Profile page
  When I update my description using "SpecialCharsDescription.json"
 Then I should see the description saved success message

 @Description @Negative @SpecialCharStart
Scenario: Description starting with special character should be rejected
  Given I am on my Profile page
  When I update my description using "SpecialCharStartDescription.json"
  Then I should see the validation error message for first character

  @Description @Negative @ScriptInjection
Scenario: Prevent HTML / script injection in profile description
  Given I am on my Profile page
  When I update my description using "ScriptInjectionDescription.json"
  Then I should see the description sanitized and not executed

