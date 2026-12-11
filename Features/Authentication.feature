Feature: Authentication

Scenario: Successful login returns 'Ok' status
	When I authenticate with valid credentials
    Then the response status code should be 200
    And the response body should contain the access token

Scenario: Authenticated user has the correct details in the response body 
    When I authenticate with valid credentials
    And I request the current authenticated user
    Then the response status code should be 200
    And the current user's ID, first name and last name should match the login response