(*  CC 2026: BDD Tests for Blood Pressure Calculator
    This file contains the feature tests for the Blood Pressure Calculator.
    It uses Gherkin syntax to define the scenarios and expected outcomes.)

Feature: Blood Pressure Classification

Scenario: Ideal blood pressure
    Given a systolic value of 118
    And a diastolic value of 76
    When I calculate the blood pressure category
    Then the category should be "Ideal"

Scenario: Pre-high blood pressure
    Given a systolic value of 125
    And a diastolic value of 78
    When I calculate the blood pressure category
    Then the category should be "PreHigh"

Scenario: High blood pressure
    Given a systolic value of 145
    And a diastolic value of 95
    When I calculate the blood pressure category
    Then the category should be "High"

Scenario: Low blood pressure
    Given a systolic value of 85
    And a diastolic value of 55
    When I calculate the blood pressure category
    Then the category should be "Low"