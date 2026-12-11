Feature: Carts

  Scenario: Add five products and validate the aggregate discount percentage
    When I add five products to a cart
    Then the response status code should be 201
    And the response should contain all five requested products
    And the aggregate discount percentage should match the product discounts

  Scenario: Delete a cart
    When I delete cart 1
    Then the response status code should be 200
    And the cart response should confirm deletion for cart 1