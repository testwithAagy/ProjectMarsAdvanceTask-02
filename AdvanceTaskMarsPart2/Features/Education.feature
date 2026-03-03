Feature: Add Education
  As a registered user
  I want to add my education details
  So that they are displayed on my profile

  # ADD EDUCATION SCENARIO

  # Positive Test - Valid Input

  @Education @Add
  Scenario: Successfully add a new education record
    Given I am on the Education tab
    When I add a new education record from "AddValidEducation.json"
    Then I should see the education added success message


  # Negative Test - Valid Input

  @Education @Add @Negative @Valid
  Scenario: Add duplicate education record should show error message
    Given I am on the Education tab
    When I add a new education record from "AddValidEducation.json"
    And I add the same education record again from "AddDuplicateEducation.json"
    Then I should see the duplicate record error message


  # Negative Test - Invalid Input

  @Education @Add @Negative @Invalid
  Scenario Outline: Add invalid education records
    Given I am on the Education tab
    When I add an invalid education record from "<JsonFile>"
    Then I should see the validation error message "<ExpectedMessage>"

    Examples:
      | JsonFile                               | ExpectedMessage                                    |
      | AddEducationNumericUniversity.json     | University name cannot contain numbers            |
      | AddEducationNumericDegree.json         | Degree name cannot contain numbers                |
      | AddEducationSpecialCharUniversity.json | University name cannot contain special characters |
      | AddEducationSpecialCharDegree.json     | Degree name cannot contain special characters     |
      | AddEducationMaxLengthFields.json       | University/Degree cannot exceed 500 characters    |
      | AddEducationMissingAnyField.json       | Please enter all the fields                       |


  # Negative Test - Destructive Input

  @Education @Add @Negative @Destructive
  Scenario Outline: Add destructive education records
    Given I am on the Education tab
    When I add an invalid education record from "<JsonFile>"
    Then I should see the validation error message "<ExpectedMessage>"

    Examples:
      | JsonFile             | ExpectedMessage                       |
      | AddEducationXSSDegree.json    | Please enter a valid Degree name      |
      | AddEducationSQLUniversity.json| Please enter a valid university name |


  # DELETE EDUCATION SCENARIO

  # Positive Test - Valid Input

  @Education @Delete @Positive @Valid
  Scenario: Successfully delete an existing education record
    Given I am on the Education tab
    When I add a new education record from "AddValidEducation.json"
    And I delete the education record "Auckland University of Technology"
    Then I should see the education deletion success message


  # Negative Test - Valid Input

  @Education @Delete @Negative @Valid
  Scenario: Attempt to delete a non-existing education record
    Given I am on the Education tab
    When I try to delete a non-existing education record
    Then nothing happens because the education record does not exist to delete
