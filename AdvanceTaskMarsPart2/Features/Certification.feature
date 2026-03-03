Feature: Add Certification
  As a registered user
  I want to add my certifications
  So that they are displayed on my profile

  # ADD CERTIFICATION

  # Positive Test - Valid Input

  @Certification @Add
  Scenario: Successfully add a new certification record
    Given I am on the Certification tab
    When I add a new certification record from "AddValidCertification.json"
    Then I should see the certification added success message


  # Negative Test - Valid Input

  @Certification @Add @Negative @Valid
  Scenario Outline: Add duplicate certification record should show error message
    Given I am on the Certification tab
    When I add a new certification record from "<OriginalFile>"
    And I add the same certification record again from "<DuplicateFile>"
    Then I should see the duplicate certification error message

    Examples:
      | OriginalFile               | DuplicateFile                |
      | AddValidCertification.json| AddValidDuplicateCertification.json |


  # Negative Test - Invalid Input

  @Certification @Add @Negative @Invalid
  Scenario Outline: Add invalid certification records
    Given I am on the Certification tab
    When I add an invalid certification record from "<JsonFile>"
    Then I should see the certification validation error message "<ExpectedMessage>"

    Examples:
      | JsonFile                               | ExpectedMessage                                                            |
      | AddNumericCertificate.json             | Certificate name cannot contain numbers                                    |
      | AddNumericCertifiedFrom.json           | Certified From cannot contain numbers                                      |
      | AddSpecialCharCertificate.json         | Certificate name cannot contain special characters                         |
      | AddSpecialCharCertifiedFrom.json       | Certified From cannot contain special characters                           |
      | AddMaxLengthCertificationFields.json   | Certificate/Certified From cannot exceed 100 chars                         |
      | AddMissingAnyCertificationField.json   | Please enter Certification Name, Certification From and Certification Year |


  # Negative Test - Destructive Input

  @Certification @Add @Negative @Destructive
  Scenario Outline: Add destructive certification records
    Given I am on the Certification tab
    When I add an invalid certification record from "<JsonFile>"
    Then I should see the certification validation error message "<ExpectedMessage>"

    Examples:
      | JsonFile                                      | ExpectedMessage                         |
      | AddDestructiveCertification_XSS.json          | Please enter a valid Degree name       |
      | AddDestructiveCertification_SQLInjection.json | Please enter a valid university name   |


  # DELETE CERTIFICATION

  # Positive Test - Valid Input

  @Certification @Delete @Positive @Valid
  Scenario: Successfully delete an existing certification record
    Given I am on the Certification tab
    When I add a new certification record from "AddValidCertification.json"
    And I delete the certification record "AWS Solutions Architect"
    Then I should see the certification deletion success message


  # Negative Test - Valid Input

  @Certification @Delete @Negative @Valid
  Scenario: Attempt to delete a non-existing certification record
    Given I am on the Certification tab
    When I try to delete a non-existing certification record
    Then nothing happens because the certification record does not exist to delete
