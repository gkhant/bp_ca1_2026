# Blood Pressure Calculator - CA1 2026 (Cathal Carey)
Blood Pressure Calculator
ASP.Net Core

### Software/Packages used: 
Application and frontend
.NET 10 / ASP.NET Core Razor Pages — application framework.

Bootstrap — styling and layout.
jQuery, jQuery Validation, and jQuery Validation Unobtrusive — client-side behavior and form validation.

Testing and coverage
xUnit 2.9.3 and xUnit Visual Studio runner 3.1.4 — unit testing.
NUnit 5.0.0 and NUnit3TestAdapter 6.4.0 — BDD test execution.
Reqnroll 3.3.4 — Gherkin/BDD scenarios with NUnit.
Microsoft.NET.Test.Sdk 17.14.1 — .NET test infrastructure.
Coverlet Collector 6.0.4 — test coverage collection.

Telemetry and code generation
Microsoft.OpenTelemetry 1.2.0 — telemetry integration.
Microsoft.VisualStudio.Web.CodeGeneration.Design 2.0.3 and Microsoft.VisualStudio.Web.CodeGeneration.Tools 2.0.3 — scaffolding/code generation.

Visual Studio, Azure, Github.

My approach was to try to follow what was covered and demonstrated during the classes. My reasoning for this is because I have no experience with CI/CD in my current role so I wouldn't know of any alternatives. To be honest, I had probably not heard of 90-95% of the applications mentioned and discussed so this is why I thought in my situation it would be a more achievable target to follow what was included in the lecture videos and slides so I would have some point of reference.

CI and analysis
GitHub Actions — CI workflow automation.
SonarQube Cloud and dotnet-sonarscanner — code analysis.
dotnet-coverage — coverage collection in the workflow.
Java 21 (Zulu) — configured for the Sonar scanner.
GitHub Actions for checkout, cache, Java setup, and .NET setup.

## 1. Branch 1 - BP_Workflow -> Created GitHub Actions Workflow
Created a workflow branch for the .NET workflow configuration
Merged into 'Master'

## 2. Branch 2 - BP_Categorisation_2026
Implemented BP Categorisation Logic as per CA1 specification
and added Colour Coding added for categorisation (as part of the new feature)  

## 3. Branch 3 - BP_NewFeature
My added feature can be described in the following 'user story' type text:

Blood Pressure Guidance

As a user of the Blood Pressure Calculator

I want my result to be colour-coded and see a link to the HSE Guidance page when my reading is 'pre-high' or 'high',

So that the result can be understood and be provided with reliable medical information

## 4. Branch 4 - BP_UnitTests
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

### New Feature Tests
The Categorisation returned is colour-coded in accordance with its value. 
When the values entered are determined to be 'pre-high' or 'high' the app will display a button that links to the HSE BP Information page

1. 120/70 - Pre High - Button is available and HSE Information Page is shown when clicked
   
   <img width="1800" height="955" alt="image" src="https://github.com/user-attachments/assets/21b2d582-0fee-44a0-97cd-a9a584232641" />

   
2. 140/90 - High - Button is available and HSE Information Page is shown when clicked

   <img width="1841" height="945" alt="image" src="https://github.com/user-attachments/assets/b2947eed-b3fe-431f-aa20-3abeaac37bd8" />
   

3. 110/70 - Ideal - No Button is displayed

   <img width="791" height="707" alt="image" src="https://github.com/user-attachments/assets/797c257c-532d-46b3-a87f-f16ec83c4052" />
   

4. 80/50 - Low - No Button is displayed

  <img width="762" height="782" alt="image" src="https://github.com/user-attachments/assets/fdc2df6f-c7ce-4eb6-9a14-bd3437f40dbf" />


Summary

A total of approximately 20 automated unit tests were implemented. The tests cover:

Blood pressure classification logic
Boundary value analysis
Input validation rules
Systolic/diastolic relationship validation

New feature was tested locally with 'dotnet run --project  BPCalculator'.

I used 'dotnet test' to run the unit test locally on Visual Studio Code:

<img width="1071" height="1157" alt="image" src="https://github.com/user-attachments/assets/3e1856ce-2a08-44d1-8b09-91aef9c9201f" />


I also ran with 'dotnet test -- logger trx' command to create a test file in the '..\BPCalculator.Tests\TestResults' folder:

<img width="457" height="947" alt="image" src="https://github.com/user-attachments/assets/cf341a4c-4168-4778-b4ca-3e2b8ad7e0b0" />


## 5. Branch 5 - BP_BDDTests
Reviewing the recordings/transcripts, and as I have very little experience in CI/CD, I followed the steps as was demonstrated during that class. I installed REQNROLL, I did need AI assistance to make sure the correct tools were installed so I could proceed with the BDD tests.

Reqnroll:
<img width="1180" height="368" alt="image" src="https://github.com/user-attachments/assets/14d9c100-3916-4684-8679-d8451c38e752" />

NUnit:
<img width="1181" height="331" alt="image" src="https://github.com/user-attachments/assets/a44d3183-e540-404b-9b46-6ce62f239e21" />

NUnit3TestAdapter
<img width="1171" height="340" alt="image" src="https://github.com/user-attachments/assets/8f45ff59-1700-424f-a401-8b88c5769658" />


Once the packages were installed I confirmed the package references:
<img width="1230" height="344" alt="image" src="https://github.com/user-attachments/assets/dd690472-593c-4d70-81c5-3d2716675331" />


### Features and Step Defintion added to the testing folder for BDD Tests
<img width="577" height="222" alt="image" src="https://github.com/user-attachments/assets/27171e32-326f-467a-8b60-f56dee906664" />

Feature:
Added one scenario for each category
<img width="802" height="721" alt="image" src="https://github.com/user-attachments/assets/e5c23649-5b53-4fdf-b4e2-4822d199c01f" />

Steps:
Again I needed assistance on this as I don't know C# at all. 
<img width="711" height="772" alt="image" src="https://github.com/user-attachments/assets/f7efa6e8-fbc1-4c4e-967e-e9a7a34c2894" />
<img width="840" height="477" alt="image" src="https://github.com/user-attachments/assets/7a367980-6d50-4f3f-95ca-ba1816d9bc5c" />

Once this was in place and saved, I got an error in the 'BloodPressureSteps.cs' due to a conflict for the 'Assert' command, as the application was already using 'Xunit' and I has added 'NUnit' with both having 'Assert' defined. I resolved this by using the full command text to ensure the step definition used 'NUnit' ->
<img width="851" height="167" alt="image" src="https://github.com/user-attachments/assets/986a2a5e-4ef7-4c7e-b5c7-d943833490cc" />

Once this error was resolved, the scenarios are executed automatically as part of the test suite using 'dotnet build' followed by 'dotnet test':
<img width="2030" height="964" alt="image" src="https://github.com/user-attachments/assets/802392a4-0680-4622-9331-67ebf5d48d31" />
<img width="855" height="650" alt="image" src="https://github.com/user-attachments/assets/a11f944d-e349-4b1e-8e57-1c95c3b84e48" />

Result: BDD and Unit Tests were run as a test suite
Total tests were 27; failed 0; succeeded 27; skipped 0.


## 6. Branch 6 - BP_CodeQuality -Code Analysis with SonarCloud (now called SonarQube Cloud)
Logged into SonarQube Cloud using Git and selected the 'free' option. Once the 'organisation' was created, I added my repo/project.

<img width="1527" height="1036" alt="image" src="https://github.com/user-attachments/assets/aaac3907-c48a-4f01-ae1c-daf7977c2e22" />

<img width="1537" height="942" alt="image" src="https://github.com/user-attachments/assets/eb375963-a6c7-4a26-b6c0-5e08cbf3f0f4" />

The results are attached here:
<img width="1601" height="970" alt="image" src="https://github.com/user-attachments/assets/4fd3552e-7660-4905-928e-878cafd05d23" />

After checking the SonarQube analysis, it had a recommendation to change '_Layout.cshtml' for the '@rendersync' to by async, so I updated accoringly:
Before ->
<img width="1521" height="970" alt="image" src="https://github.com/user-attachments/assets/f9f1b4db-3876-4307-ab49-18b35fad999b" />

Code Change ->
<img width="921" height="482" alt="image" src="https://github.com/user-attachments/assets/b0faf4d8-bd10-4bcb-bb49-5d7b669de749" />

After ->
<img width="921" height="482" alt="image" src="https://github.com/user-attachments/assets/efa1a6b1-2ace-481a-9688-fc88ab0d0478" />

No issues on SonarQube
<img width="1482" height="617" alt="image" src="https://github.com/user-attachments/assets/63bd6f33-67e7-46e4-8955-66750de79c71" />

I added a new workflow for SonarQube by switching the project within to 'CI-Based' rather than automatic and adding the token to the secrets within the Repo (I deliberately ignore the 'skip secret' option, as the secret setup was part of the course so I chose to align with that approach):
<img width="1487" height="1041" alt="image" src="https://github.com/user-attachments/assets/d5bcf371-e61d-46d3-a942-d4faab72f606" />

<img width="1487" height="1041" alt="image" src="https://github.com/user-attachments/assets/de97de69-c320-4198-a781-cc623b6dab47" />
<img width="1190" height="695" alt="image" src="https://github.com/user-attachments/assets/a68ac609-73ff-46ed-a91a-e762b579e404" />

The new SonarQube related workflow was added:
<img width="1985" height="1056" alt="image" src="https://github.com/user-attachments/assets/53e5373f-56c7-4fd1-ab1b-dfcb42ab4ef2" />

And can be seen under actions:
<img width="1257" height="776" alt="image" src="https://github.com/user-attachments/assets/93c0d4bb-456a-4098-a6f0-7a078086a284" />


## 7. Branch 7 - BP_DependencyCheck
Added the Dependency Check workflow (needed AI assistance with the YAML file), to check for project dependencies for known vulnerabilities. THis will run on push and pull requests to the 'master' branch (with the option to run manually if required).
A HTML report is generated which is included as a workflow 'artifact'.
<img width="1667" height="1142" alt="image" src="https://github.com/user-attachments/assets/0b797ebd-0c7d-48cd-9f78-cca8466d1b95" />

Report as Workflow Artifact ->
<img width="1537" height="1045" alt="image" src="https://github.com/user-attachments/assets/2b0a3393-b5d6-4a23-8f08-f9bf7c6ff745" />

Screenshot of summary findings ->
<img width="1542" height="1082" alt="image" src="https://github.com/user-attachments/assets/e2623e39-9f6d-498f-842c-55615dcc553f" />


## 8. Branch 8 - BP_FixDependencies
The OWASP Dependency Check Report identified high-severity findings for JQuery across four library files. These were updated to utilise version 1.22.1. The 'escapeHtml' was also enabled to resolve the cross site scripting through validation messages vulnerability also. (AI assistance was required for this).  

The application was tested locally again to ensure the app was still functioning as expected; and then the updates were pushed As can be seen from the Dependency Report, the 'high' severity issues have been dealt with.

Update of files to use 1.22.1 ->
<img width="1391" height="195" alt="image" src="https://github.com/user-attachments/assets/347f3be5-bf37-4651-8901-2e13fe0d5c33" />

Enablement of 'escapeHtml' ->
<img width="1032" height="252" alt="image" src="https://github.com/user-attachments/assets/a30d5c28-ea0c-4fa3-8c96-0b4a77c4e9a7" />


Dependency Check Report (v2)->
<img width="1255" height="1090" alt="image" src="https://github.com/user-attachments/assets/1c013828-e157-4f58-83df-ac82cfa14c06" />

The 'medium' severities were removed by updating the jquery version to 3.8.0 
<img width="1626" height="86" alt="image" src="https://github.com/user-attachments/assets/2e3790ee-fb46-4b95-a1b6-596f3c6a5871" />

App was retested locally successfully and then pushed to merge with the master branch. The Dependency Check Workflow ran with the report confirming no open vulnerabilities
<img width="1462" height="947" alt="image" src="https://github.com/user-attachments/assets/215778a5-3c2c-47d4-89ed-e2cd0e06019e" />


# Continuous Deployment Section

## Web App creation and Setup of Staging area for Deployment
Based on the lecture slides/transcripts/recording I created a Web App for my Application. I did struggle with this for a bit as I was confused over the correct tier option to allow the creation of the Deployment Slot for the 'Staging'. In the end, upgraded to the 'S1' tier so I could get this done.

Resource Group was created: cc-rg-bmi-lab20261005

<img width="887" height="384" alt="image" src="https://github.com/user-attachments/assets/d3dc219c-9c7a-45b5-9956-767c200a4803" />

Web App:

<img width="913" height="365" alt="image" src="https://github.com/user-attachments/assets/35862300-c2d9-44f0-8541-244c6353074a" />

With the changed pricing tier, I created a Deployment Slot for 'staging', to facilitate the 'Blue-Green' strategy as discussed during the classes. 
My reasoning for this approach is that it reflects what I would be used to in my day to day working life; make changes/new development in DEV, move to QA for testing TAT/BAT, and move to Production once the change/new development testing is approved and signed off. As I work between SAP ERP systems, CI/CD is not reflected in my role per se, the 'old' system would be Waterfall/Release based whereas the S4 HANA would be a combination of Release Management and the CI/CD approach depending on which technology stack you are on.

<img width="928" height="392" alt="image" src="https://github.com/user-attachments/assets/e3c45037-6d18-4514-9178-dd1ac78f2c87" />

Staging Slot setup:

<img width="783" height="407" alt="image" src="https://github.com/user-attachments/assets/bfe5a2ef-c0fd-4f58-a26d-bb80e946578a" />

Workflow file generated:

<img width="902" height="373" alt="image" src="https://github.com/user-attachments/assets/254df473-ceff-479f-a2a1-0ef7fcf1d142" />


Staging Deployment Workflow:

<img width="668" height="310" alt="image" src="https://github.com/user-attachments/assets/57445d41-5d28-46ec-92d0-d51ffbc83f8a" />


App Running in 'Staging':

<img width="613" height="422" alt="image" src="https://github.com/user-attachments/assets/7b470cfb-6cab-4d42-885a-12bde3abb1bd" />


Basic Unit Tests:

| Test No.| Test Scenario | Expected Result | HSE Link Yes/No? |
|---|---|---|---|
| 1 | 110 / 70 | Ideal (Green Test) | No |
| 2 | 125 / 78 | Pre-High (Amber Text) | Yes |
| 3 | 110 / 70 | High (Red text) | Yes |
| 4 | 80 / 50 | Low | No (Blue Test) |
| 5 | 110 / 70 | Validation Error | N/A |



Test 1 - Result -> As Expected:

<img width="500" height="447" alt="image" src="https://github.com/user-attachments/assets/c762d90c-01da-421b-93c6-0c3aa998b8e4" />


Test 2 - Result -> As Expected:


<img width="531" height="437" alt="image" src="https://github.com/user-attachments/assets/025991b2-a2a9-4537-a182-1356dc35fd72" />


Test 3 - Result -> As Expected:

<img width="511" height="447" alt="image" src="https://github.com/user-attachments/assets/e48b88e4-fa2d-45ed-acbf-777b2036a756" />


Test 4 - Result -> As Expected:

<img width="491" height="458" alt="image" src="https://github.com/user-attachments/assets/d13c58d7-9068-46ec-8d0a-75895d9b24b4" />


Test 5 - Result -> As Expected:

<img width="497" height="456" alt="image" src="https://github.com/user-attachments/assets/81dcada8-361a-4aa4-9fb0-c4d0c5d4aa86" />



## Branch 9 - BP_Telemetry 

Added Telemetry package to Repo:
I initially tried to do this through Azure but the 'Application Insights' did would not work. After much troubleshooting, I decided to go back to what was shown during the classes.

<img width="1362" height="646" alt="image" src="https://github.com/user-attachments/assets/721cb89e-cd88-4ee8-b7f3-aa17ab2daaa9" />

Updated 'Startup.cs' for the Telemetry setup (AI Assisited) with 'Staging' slot settings changed/verified in Azure e.g the connection string:

<img width="1327" height="757" alt="image" src="https://github.com/user-attachments/assets/f852c6c1-7edc-4d4a-bf75-ef3d2cc0022e" />


Updated 'build.yml' file after failed checks at sonarqube during Pull Request, however I don't think the problem is reolved:

<img width="1626" height="1117" alt="image" src="https://github.com/user-attachments/assets/85dbe25a-9512-4b1e-8533-80b4ac3a891a" />

Re-ran my Staging slot and telemetry can be seen:

<img width="1842" height="995" alt="image" src="https://github.com/user-attachments/assets/e6230d51-862e-4b25-be80-f344d862bedb" />

<img width="2247" height="1137" alt="image" src="https://github.com/user-attachments/assets/a7b1029f-3402-46c6-9ca4-944c033c4b9a" />

Staging deployment Confirmed:
<img width="2185" height="1222" alt="image" src="https://github.com/user-attachments/assets/1c903606-2921-4729-ba29-ee194ba36676" />

Deployment Slot 'swapped' in Azure to use Production:

<img width="2282" height="317" alt="image" src="https://github.com/user-attachments/assets/947715a7-61d7-442a-abe0-e9a873692a76" />

App running in Production URL:

<img width="832" height="905" alt="image" src="https://github.com/user-attachments/assets/c9fcb493-74f4-4877-9572-90d08560bb23" />

Due to time constraints, the final piece of the assignment I think I can manage to achieve, is a very simple Performance Test from VS Code.
It only represents small sequential response-time check and nothing else, e.g not a load test or End to Wnd. 
<img width="920" height="1007" alt="image" src="https://github.com/user-attachments/assets/81b0ce4a-373b-4346-b3f4-25f6f80e85ef" />

This is where my report finishes and unfortunately I have not managed to complete the whole assignment which I was originally quite confident of, but alas my current place of work has placed huge demands on my time over the last couple of months so the time I thought I'd have was not as expected so I have fallen short.


