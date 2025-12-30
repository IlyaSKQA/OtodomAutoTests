Feature: Otodom.pl searching

  Scenario: Verify authorization
    Given I am logged in the Otodom MP
    When I filled in a search panel and clicked a search button
    Then I see that a price result is in the selected range
    When I set a surface areas
    Then I see that surface areas are in the selected range
    When I open the offer
    Then I see that price and rooms and surface are valid