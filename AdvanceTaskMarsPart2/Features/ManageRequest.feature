Feature: Manage Requests
As a registered user
  I want to receive, send, and complete service requests
  So that I can manage my service interactions efficiently


  @ManageRequest @Received @Accept @Positive
  Scenario Outline: Verify user can accept a pending received request
    Given I am logged in
    And I navigate to Manage Requests page
    And I open Received Requests tab
    When I accept the received request using "<jsonFile>"
    Then the request should be accepted successfully

    Examples:
      | jsonFile                       |
      | ReceivedRequest_Positive.json |


  @ManageRequest @Received @Accept @Negative
  Scenario Outline: Verify accepting a non-existing received request does not affect data
    Given I am logged in
    And I navigate to Manage Requests page
    And I open Received Requests tab
    When I attempt to accept a non-existing received request using "<jsonFile>"
    Then the request should not be accepted

    Examples:
      | jsonFile                      |
      | ReceivedRequest_Invalid.json |


  @ManageRequest @Received @Accept @Destructive
  Scenario Outline: Verify system safely handles multiple rapid accept clicks
    Given I am logged in
    And I navigate to Manage Requests page
    And I open Received Requests tab
    When I rapidly accept the same received request using "<jsonFile>"
    Then the request should be accepted only once

    Examples:
      | jsonFile                       |
      | ReceivedRequest_Positive.json |


@ManageRequest @Received @Decline @Positive
Scenario Outline: Verify user can decline a pending received request
    Given I am logged in
    And I navigate to Manage Requests page
    And I open Received Requests tab
    When I decline the received request using "<jsonFile>"
    Then the request should be declined successfully

Examples:
    | jsonFile                       |
    | ReceivedRequest_Decline_Positive.json  |

@ManageRequest @Received @Decline @Negative
Scenario: Decline non existing received request
When I decline the received request using "ReceivedRequest_Decline_Negative.json"
Then the request should not be declined

@ManageRequest @Received @Decline @Negative@Destructive
Scenario: Decline request repeatedly
When I attempt to decline the same request multiple times using "ReceivedRequest_Decline_Positive.json"
Then the system should handle multiple decline attempts gracefully


@ManageRequest @Complete @Positive
Scenario Outline: Verify user can complete a received request successfully
  Given I am logged in
  And I navigate to Manage Requests page
  And I open Received Requests tab
  When I accept and complete the received request using "<jsonFile>"
  Then the request should be completed successfully

Examples:
  | jsonFile                         |
  | CompleteRequest_Positive.json   |



@ManageRequest @Complete @Negative
Scenario Outline: Verify completing a request without accepting does not work
  Given I am logged in
  And I navigate to Manage Requests page
  And I open Received Requests tab
  When I attempt to complete without accepting using "<jsonFile>"
  Then the request should not be completed

Examples:
  | jsonFile                              |
  | CompleteRequest_NotAccepted.json     |


@ManageRequest @Complete @Negative
Scenario Outline: Verify completing a non-existing request does not affect system
  Given I am logged in
  And I navigate to Manage Requests page
  And I open Received Requests tab
  When I attempt to complete a non-existing request using "<jsonFile>"
  Then the request should not be completed

Examples:
  | jsonFile                               |
  | CompleteRequest_Invalid.json          |



@ManageRequest @Complete @Destructive
Scenario Outline: Verify system safely handles multiple rapid complete clicks
  Given I am logged in
  And I navigate to Manage Requests page
  And I open Received Requests tab
  When I rapidly complete the same accepted request using "<jsonFile>"
  Then the request should be completed only once

Examples:
  | jsonFile                         |
  | CompleteRequest_Positive.json   |


@ManageRequest @Sent @Withdraw @Positive
Scenario Outline: Verify user can withdraw a pending sent request successfully
  Given I am logged in
  And I navigate to Manage Requests page
  And I open Sent Requests tab
  When I withdraw the sent request using "<jsonFile>"
  Then the sent request should be withdrawn successfully

Examples:
  | jsonFile                           |
  | SentRequest_Withdraw_Positive.json |



@ManageRequest @Sent @Withdraw @Positive @SentRequests
Scenario: Complete a pending sent request successfully
    Given I am logged in
    And I navigate to Manage Requests page
    And I open Sent Requests tab
    When I complete the sent request using "SentRequest_Complete_Positive.json"
    Then the sent request should be completed successfully


@ManageRequest @Sent @Withdraw @Positive @SentRequests
Scenario: Attempt to complete a non-existing sent request
    Given I am logged in
    And I navigate to Manage Requests page
    And I open Sent Requests tab
    When I attempt to complete the sent request using "SentRequest_Complete_NonExisting.json"
    Then the sent request should not be completed as it does not exist


@ManageRequest @Sent @Withdraw @Positive @SentRequests
Scenario: Submit a review for a completed sent request successfully
    Given I am logged in
    And I navigate to Manage Requests page
    And I open Sent Requests tab
    When I open the review modal for the completed request using "SentRequest_Review_Positive.json"
    And I submit the review with comment and ratings
    Then the review should be submitted successfully

@ManageRequest@SentRequests @Review
Scenario: Attempt to review a non-completed request
     Given I am logged in
    And I navigate to Manage Requests page
    And I open Sent Requests tab
    When I attempt to open the review modal using "SentRequest_Review_Negative.json"
    Then the review modal should not open