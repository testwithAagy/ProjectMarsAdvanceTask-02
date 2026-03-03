Feature: Change Password
  As a logged-in user
  I want to change my account password
  So that I can update my credentials securely

  @ChangePassword @Positive
  Scenario: Successfully change password
    Given I am logged in 
    When I change my password using "ChangePasswordValid.json"
    Then I should see a password change success message

  @ChangePassword @Negative 
  Scenario: Change password with incorrect current password
    Given I am logged in
    When I change my password using "ChangePasswordInvalidCurrent.json"
    Then I should see an error toast message "Password Verification Failed"

 @ChangePassword @Negative
 Scenario: New and Confirm Password Mismatch
    Given I am logged in
    When I change my password using "ChangePasswordMismatch.json"
    Then I should see an error toast message "Passwords does not match"

@ChangePassword @Negative
Scenario: Empty password fields
    Given I am logged in
    When I change my password using "ChangePasswordEmptyFields.json"
    Then I should see an error toast message "Passwords required at least 6 characters"

@ChangePassword @Negative
Scenario: Same current and new password
    Given I am logged in
    When I change my password using "ChangePasswordSameOldAndNew.json"
    Then I should see an error toast message "Current Password and New Password should not be same"


@ChangePassword @Negative @WeakPassword
Scenario Outline: Weak password or password requirement validation
    Given I am logged in
    When I change my password using "<jsonFile>"
    Then I should see an error toast message "<expectedMessage>"

Examples:
    | jsonFile                      | expectedMessage                         |
    | ChangePassword_NoUpper.json  | Password must contain uppercase letter |
    | ChangePassword_NoLower.json  | Password must contain lowercase letter |
    | ChangePassword_NoNumber.json | Password must contain a number         |
    | ChangePassword_NoSpecial.json| Password must contain special char     |
    | ChangePassword_TooShort.json | Passwords required at least 6 characters |

@ChangePassword @Negative @Destructive
Scenario: Very long password input
    Given I am logged in
    When I change my password using "ChangePasswordVeryLong.json"
    Then I should see an error toast message "Password length exceeds allowed limit"