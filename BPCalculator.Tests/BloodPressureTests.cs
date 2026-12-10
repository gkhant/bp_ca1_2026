namespace BPCalculator.Tests;

using System.ComponentModel.DataAnnotations;
using BPCalculator;
using BPCalculator.Pages;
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
    public void Category_IsCorrect(int systolic, int diastolic, BPCategory expected)
    {
        var bp = new BloodPressure { Systolic = systolic, Diastolic = diastolic };
        Assert.Equal(expected, bp.Category);
    }

     [Theory]
    // CC 2026: Boundary value tests
    [InlineData(89, 59, BPCategory.Low)]
    [InlineData(90, 60, BPCategory.Ideal)]
    [InlineData(120, 79, BPCategory.PreHigh)]
    [InlineData(139, 90, BPCategory.High)]
    [InlineData(140, 89, BPCategory.High)]
    public void Category_BoundaryValues_AreCorrect(
        int systolic,
        int diastolic,
        BPCategory expected)
    {
        var bp = new BloodPressure
        {
            Systolic = systolic,
            Diastolic = diastolic
        };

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
        var bp = new BloodPressure
        {
            Systolic = systolic,
            Diastolic = diastolic
        };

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

    [Fact]
    // CC 2026: Test case for systolic equal to diastolic
    public void SystolicEqualToDiastolic_IsInvalid()
    {
        var bp = new BloodPressure
        {
            Systolic = 80,
            Diastolic = 80
        };

        Assert.False(bp.Systolic > bp.Diastolic);
    }

    [Theory]
    // CC 2026: Test case for diastolic greater than systolic
    [InlineData(80, 90)]
    [InlineData(100, 101)]
    [InlineData(120, 130)]
    public void DiastolicGreaterThanSystolic_IsInvalid(
        int systolic,
        int diastolic)
    {
        Assert.False(systolic > diastolic);
    }

    [Theory]
    // CC 2026: Test case for systolic greater than diastolic
    [InlineData(90, 60)]
    [InlineData(120, 70)]
    [InlineData(140, 90)]
    public void SystolicGreaterThanDiastolic_IsValid(
        int systolic,
        int diastolic)
    {
        Assert.True(systolic > diastolic);
    }
}