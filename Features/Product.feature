Feature: Products

   Scenario: Verify the price of iPhone 13 Pro 
    When I search products for 'iPhone 13 Pro'
    Then the response status code should be 200
    And the iPhone 13 Pro price should match the expected data

  Scenario: Retrieve only the 15th product using pagination
    When I request product number 15 using pagination    
    Then the response status code should be 200
    And the response should contain only one product
    And the 15th product ID, title and price should match the expected data

  Scenario: Update the title of product 121
    When I update the title of product 121 to "Updated product 121 title"
    Then the response status code should be 200
    And the returned product 121 title should match "Updated product 121 title"