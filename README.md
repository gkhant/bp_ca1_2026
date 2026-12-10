# Blood Pressure Calculator - CA1 2026 (Cathal Carey)
Blood Pressure Calculator
ASP.Net Core

# 1. Branch 1 - BP_Workflow -> Created GitHub Actions Workflow
Created a workflow branch for the .NET workflow configuration
Merged into 'Master'

# 2. Branch 2 - BP_Categorisation_2026
Implemented BP Categorisation Logic as per CA1 specification
and added Colour Coding added for categorisation 

# 3. Branch 3 - BP_UnitTests
Created Unit tests for the following:


General Testing with values for the Categorisation verification
### General Categorisation Tests
| Test Scenario | Expected Category |
|---|---|
| 70 / 40 | Low Blood Pressure |
| 90 / 60 | Ideal Blood Pressure |
| 119 / 79 | Ideal Blood Pressure |
| 120 / 70 | Pre-High Blood Pressure |
| 130 / 85 | Pre-High Blood Pressure |
| 140 / 90 | High Blood Pressure |
| 180 / 100 | High Blood Pressure |



Boundary Value Tests - Ensure correct category transitions at boundary limits
### Boundary Value Tests
| Test Scenario | Expected Category |
|---|---|
| 89 / 59 | Low Blood Pressure |
| 90 / 60 | Ideal Blood Pressure |
| 120 / 79 | Pre-High Blood Pressure |
| 139 / 90 | High Blood Pressure |
| 140 / 89 | High Blood Pressure |



Validation Test that the input range restrictions defined in the BloodPressure model correctly reject invalid values.
### Validation Tests

| Test Scenario | Expected Result |
|---|---|
| Systolic = 69 | Validation Failure |
| Systolic = 191 | Validation Failure |
| Diastolic = 39 | Validation Failure |
| Diastolic = 101 | Validation Failure |



Systolic and Diastolic Relationship Tests - Additional tests to verify the rule that the systolic pressure must be greater than the diastolic pressure.
### Systolic and Diastolic Relationship Tests

| Test Scenario | Expected Result |
|---|---|
| 80 / 80 | Invalid |
| 80 / 90 | Invalid |
| 100 / 101 | Invalid |
| 120 / 130 | Invalid |
| 90 / 60 | Valid |
| 120 / 70 | Valid |
| 140 / 90 | Valid |



Summary

A total of approximately 20 automated unit tests were implemented. The tests cover:

Blood pressure classification logic
Boundary value analysis
Input validation rules
Systolic/diastolic relationship validation

I used 'dotnet test' to run the unit test locally on Visual Studio Code:

<img width="1071" height="1157" alt="image" src="https://github.com/user-attachments/assets/3e1856ce-2a08-44d1-8b09-91aef9c9201f" />


I also ran with 'dotnet test -- logger trx' command to create a test file in the '..\BPCalculator.Tests\TestResults' folder:

<img width="457" height="947" alt="image" src="https://github.com/user-attachments/assets/cf341a4c-4168-4778-b4ca-3e2b8ad7e0b0" />


