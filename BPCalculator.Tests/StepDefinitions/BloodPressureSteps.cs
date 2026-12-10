using NUnit.Framework;
using Reqnroll;
using BPCalculator;

namespace BPCalculator.Tests.StepDefinitions;

[Binding]
public class BloodPressureSteps
{
    private int _systolic;
    private int _diastolic;

    private BPCategory _result;

    [Given(@"a systolic value of (.*)")]
    public void GivenASystolicValueOf(int systolic)
    {
        _systolic = systolic;
    }

    [Given(@"a diastolic value of (.*)")]
    public void GivenADiastolicValueOf(int diastolic)
    {
        _diastolic = diastolic;
    }

    [When(@"I calculate the blood pressure category")]
    public void WhenICalculateTheBloodPressureCategory()
    {
        var bp = new BloodPressure
        {
            Systolic = _systolic,
            Diastolic = _diastolic
        };

        _result = bp.Category;
    }

    [Then(@"the category should be ""(.*)""")]
    public void ThenTheCategoryShouldBe(string expected)
    {
        NUnit.Framework.Assert.That(_result.ToString(), Is.EqualTo(expected));
    }
}