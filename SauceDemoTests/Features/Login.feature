Feature: Login

  Scenario: Successful login and validate all product names
    Given I am on the login page
    When I login with username "standard_user" and password "secret_sauce"
    Then I should see all product names on the inventory page

  Scenario: Unsuccessful login with invalid credentials
    Given I am on the login page
    When I login with username "locked_out_user" and password "wrong_password"
    Then I should see an error message "Epic sadface: Username and password do not match any user in this service"