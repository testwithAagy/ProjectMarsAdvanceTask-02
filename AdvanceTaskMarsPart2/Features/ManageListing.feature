Feature: Manage Listing 

  @ManageListing
  Scenario Outline: Verify listing view functionality
    Given I am logged in 
    And I navigate to Manage Listing page
    When I view the listing with "<jsonFile>"
    Then I should see the listing details correctly

    Examples:
      | jsonFile                   |
      | ManageListingView_Positive.json |
      | ManageListingView_Empty.json    |
      | ManageListingView_Invalid.json  |

  

@ManageListing
Scenario Outline: Verify listing edit functionality
    Given I am logged in
    And I navigate to Manage Listing page
    When I edit the listing using "<originalJson>" with updated data from "<updatedJson>"
    Then I should see the listing updated correctly

Examples:
    | originalJson               | updatedJson                 |
    | ManageListingView_Positive.json | ManageListing_Updated.json |


@ManageListing @Negative
Scenario Outline: Verify negative edit listing scenarios
  Given I am logged in
  And I navigate to Manage Listing page
  When I edit the listing using "<originalJson>" with updated data from "<updatedJson>"
  Then I should see validation error message

  Examples:
    | originalJson                     | updatedJson                          |
    | ManageListingView_Positive.json | ManageListingEdit_EmptyTitle.json   |
    | ManageListingView_Positive.json | ManageListingEdit_EmptyDesc.json    |
    | ManageListingView_Positive.json | ManageListingEdit_BothEmpty.json    |
    | ManageListingView_Positive.json | ManageListingEdit_ShortValues.json  |
    | ManageListingView_Positive.json | ManageListingEdit_SqlInjection.json |
    | ManageListingView_Positive.json | ManageListingEdit_Xss.json          |


   @ManageListing @Delete @Positive
  Scenario Outline: Verify user can delete an existing listing
    Given I am logged in
    And I navigate to Manage Listing page
    When I delete the listing using "<jsonFile>"
    Then the listing should be deleted successfully

    Examples:
      | jsonFile                        |
      | ManageListingView_Positive.json |


  @ManageListing @Delete @Negative
  Scenario Outline: Verify deleting non-existing listing does not affect data
    Given I am logged in
    And I navigate to Manage Listing page
    When I attempt to delete a non existing listing using "<jsonFile>"
    Then the listing should not be deleted

    Examples:
      | jsonFile                         |
      | ManageListingDelete_Invalid.json |    



  @ManageListing @Toggle @Positive
  Scenario Outline: Verify toggling listing status shows correct toast for enable/disable
    Given I am logged in
    And I navigate to Manage Listing page
    When I toggle the listing status using "<jsonFile>"
    Then the listing status should be toggled successfully

    Examples:
      | jsonFile                         |
      | ManageListing_Enable.json        |  
      | ManageListing_Disable.json       |  


@ManageListing @Toggle @Negative
Scenario Outline: Verify toggling non-existing listing does not affect data
  Given I am logged in
  And I navigate to Manage Listing page
  When I attempt to toggle the status of a non-existing listing using "<jsonFile>"
  Then I should see a message indicating listing not found or no action taken

  Examples:
    | jsonFile                        |
    | ManageListingToggle_Invalid.json |
