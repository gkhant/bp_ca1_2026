namespace BPCalculator.Tests;

using System.ComponentModel.DataAnnotations;
using BPCalculator;
using Xunit;
public class BloodPressureTests
{
    [Theory]
    // CC 2026:Test cases for different blood pressure categories
    [InlineData(70, 40, BPCategory.Low)]
    [InlineData(120, 70, BPCategory.PreHigh)]
    [InlineData(130, 85, BPCategory.PreHigh)]
    [InlineData(140, 90, BPCategory.High)]
    [InlineData(180, 100, BPCategory.High)]
    [InlineData(90, 60, BPCategory.Ideal)]
    [InlineData(119, 79, BPCategory.Ideal)]

    // CC 2026:Test cases for invalid blood pressure values (edge cases)
    public void Category_IsCorrect(int systolic, int diastolic, BPCategory expected)
    {
        var bp = new BloodPressure { Systolic = systolic, Diastolic = diastolic };
        Assert.Equal(expected, bp.Category);
    }

    [Theory]
    [InlineData(69, 70, nameof(BloodPressure.Systolic))]
    [InlineData(191, 70, nameof(BloodPressure.Systolic))]
    [InlineData(120, 39, nameof(BloodPressure.Diastolic))]
    [InlineData(120, 101, nameof(BloodPressure.Diastolic))]
    public void Validation_FlagsValuesOutsideAllowedRange(
        int systolic,
        int diastolic,
        string invalidProperty)
    {
        var bp = new BloodPressure { Systolic = systolic, Diastolic = diastolic };
        var validationResults = new List<ValidationResult>();
        var isValid = Validator.TryValidateObject(
            bp,
            new ValidationContext(bp),
            validationResults,
            validateAllProperties: true);

        Assert.False(isValid);
        Assert.Contains(
            validationResults,
            result => result.MemberNames.Contains(invalidProperty));
    }
}
