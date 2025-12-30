Feature: Otodom.pl authorization

  Scenario: Verify authorization
    Given I open the Otodom MP
    When I opened the Otodom MP
    Then I see that the Otodom main page is opened
    When I click My Account button
    When I login
    Then I see that I am logged in