Feature: Otodom.pl authorization

  Scenario: Verify authorization
    Given I open the Otodom MP
    When I opened the Otodom MP
    Then I see that the Otodom main page is opened
    When I click My Account button
    When I login
    Then I see that I am logged in
    When I filled in a search panel and clicked a search button
    Then I see that a price result is in the selected range
    When I set a surface areas
    Then I see that surface areas are in the selected range
    When I open the offer
    Then I see that price and rooms and surface are valid