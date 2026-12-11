Feature: Users

Scenario: Count users with red hair
    When I request users filtered by hair color 'Red'
    Then the response status code should be 200
    And the response should report the red-haired user count
    And every returned user should have red hair

Scenario: Add a user with a complete profile
    When I create a new user
    Then the response status code should be 201
    And the created user details should match the submitted details