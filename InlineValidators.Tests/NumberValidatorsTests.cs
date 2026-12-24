using System;
using Xunit;

namespace InlineValidators.Tests;

public class NumberValidatorsTests
{
    private const string ParameterName = "parameter1";
    private const string CustomErrorMessage = "A custom error message goes here.";

    // 2^53 is the largest value at which a double can still represent every integer.
    private const long LargeValue = 9007199254740992;

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("\t")]
    public void NumberValidators_ValidateParameterName(string parameterName)
    {
        Assert.Equal("parameterName", Assert.ThrowsAny<ArgumentException>(() => IV.EnsureIsGreaterThan(parameterName, 1.5, 0.5)).ParamName);
        Assert.Equal("parameterName", Assert.ThrowsAny<ArgumentException>(() => IV.EnsureIsGreaterThanOrEqualTo(parameterName, 1.5, 0.5)).ParamName);
        Assert.Equal("parameterName", Assert.ThrowsAny<ArgumentException>(() => IV.EnsureIsLessThan(parameterName, 0.5, 1.5)).ParamName);
        Assert.Equal("parameterName", Assert.ThrowsAny<ArgumentException>(() => IV.EnsureIsLessThanOrEqualTo(parameterName, 0.5, 1.5)).ParamName);
        Assert.Equal("parameterName", Assert.ThrowsAny<ArgumentException>(() => IV.EnsureIsGreaterThan(parameterName, 2L, 1L)).ParamName);
        Assert.Equal("parameterName", Assert.ThrowsAny<ArgumentException>(() => IV.EnsureIsGreaterThanOrEqualTo(parameterName, 2L, 1L)).ParamName);
        Assert.Equal("parameterName", Assert.ThrowsAny<ArgumentException>(() => IV.EnsureIsLessThan(parameterName, 1L, 2L)).ParamName);
        Assert.Equal("parameterName", Assert.ThrowsAny<ArgumentException>(() => IV.EnsureIsLessThanOrEqualTo(parameterName, 1L, 2L)).ParamName);
    }

    [Fact]
    public void NumberValidators_ThrowForNullValues()
    {
        Assert.Equal(ParameterName, Assert.Throws<ArgumentNullException>(() => IV.EnsureIsGreaterThan(ParameterName, (double?)null, 0)).ParamName);
        Assert.Equal(ParameterName, Assert.Throws<ArgumentNullException>(() => IV.EnsureIsGreaterThanOrEqualTo(ParameterName, (double?)null, 0)).ParamName);
        Assert.Equal(ParameterName, Assert.Throws<ArgumentNullException>(() => IV.EnsureIsLessThan(ParameterName, (double?)null, 0)).ParamName);
        Assert.Equal(ParameterName, Assert.Throws<ArgumentNullException>(() => IV.EnsureIsLessThanOrEqualTo(ParameterName, (double?)null, 0)).ParamName);
        Assert.Equal(ParameterName, Assert.Throws<ArgumentNullException>(() => IV.EnsureIsGreaterThan(ParameterName, (long?)null, 0)).ParamName);
        Assert.Equal(ParameterName, Assert.Throws<ArgumentNullException>(() => IV.EnsureIsGreaterThanOrEqualTo(ParameterName, (long?)null, 0)).ParamName);
        Assert.Equal(ParameterName, Assert.Throws<ArgumentNullException>(() => IV.EnsureIsLessThan(ParameterName, (long?)null, 0)).ParamName);
        Assert.Equal(ParameterName, Assert.Throws<ArgumentNullException>(() => IV.EnsureIsLessThanOrEqualTo(ParameterName, (long?)null, 0)).ParamName);
    }

    [Theory]
    [InlineData(1.5, 1.5)]
    [InlineData(1.0, 1.5)]
    [InlineData(double.NegativeInfinity, 0)]
    public void EnsureIsGreaterThan_Double_ThrowsForValuesOutOfRange(double parameterValue, double minimumValue)
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => IV.EnsureIsGreaterThan(ParameterName, parameterValue, minimumValue));
        Assert.Equal(ParameterName, exception.ParamName);
        Assert.StartsWith($"The parameter must be greater than '{minimumValue}'.", exception.Message);
    }

    [Theory]
    [InlineData(1.0, 1.5)]
    [InlineData(double.NegativeInfinity, 0)]
    public void EnsureIsGreaterThanOrEqualTo_Double_ThrowsForValuesOutOfRange(double parameterValue, double minimumValue)
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => IV.EnsureIsGreaterThanOrEqualTo(ParameterName, parameterValue, minimumValue));
        Assert.Equal(ParameterName, exception.ParamName);
        Assert.StartsWith($"The parameter must be greater than or equal to '{minimumValue}'.", exception.Message);
    }

    [Theory]
    [InlineData(1.5, 1.5)]
    [InlineData(2.0, 1.5)]
    [InlineData(double.PositiveInfinity, 0)]
    public void EnsureIsLessThan_Double_ThrowsForValuesOutOfRange(double parameterValue, double maximumValue)
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => IV.EnsureIsLessThan(ParameterName, parameterValue, maximumValue));
        Assert.Equal(ParameterName, exception.ParamName);
        Assert.StartsWith($"The parameter must be less than '{maximumValue}'.", exception.Message);
    }

    [Theory]
    [InlineData(2.0, 1.5)]
    [InlineData(double.PositiveInfinity, 0)]
    public void EnsureIsLessThanOrEqualTo_Double_ThrowsForValuesOutOfRange(double parameterValue, double maximumValue)
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => IV.EnsureIsLessThanOrEqualTo(ParameterName, parameterValue, maximumValue));
        Assert.Equal(ParameterName, exception.ParamName);
        Assert.StartsWith($"The parameter must be less than or equal to '{maximumValue}'.", exception.Message);
    }

    [Theory]
    [InlineData(double.NaN, 0)]
    [InlineData(0, double.NaN)]
    [InlineData(double.NaN, double.NaN)]
    public void NumberValidators_Double_ThrowForNaN(double parameterValue, double boundary)
    {
        Assert.Equal(ParameterName, Assert.Throws<ArgumentOutOfRangeException>(() => IV.EnsureIsGreaterThan(ParameterName, parameterValue, boundary)).ParamName);
        Assert.Equal(ParameterName, Assert.Throws<ArgumentOutOfRangeException>(() => IV.EnsureIsGreaterThanOrEqualTo(ParameterName, parameterValue, boundary)).ParamName);
        Assert.Equal(ParameterName, Assert.Throws<ArgumentOutOfRangeException>(() => IV.EnsureIsLessThan(ParameterName, parameterValue, boundary)).ParamName);
        Assert.Equal(ParameterName, Assert.Throws<ArgumentOutOfRangeException>(() => IV.EnsureIsLessThanOrEqualTo(ParameterName, parameterValue, boundary)).ParamName);
    }

    [Fact]
    public void NumberValidators_Double_ReturnValidValues()
    {
        Assert.Equal(1.5, IV.EnsureIsGreaterThan(ParameterName, 1.5, 1.0));
        Assert.Equal(1.5, IV.EnsureIsGreaterThanOrEqualTo(ParameterName, 1.5, 1.5));
        Assert.Equal(1.5, IV.EnsureIsLessThan(ParameterName, 1.5, 2.0));
        Assert.Equal(1.5, IV.EnsureIsLessThanOrEqualTo(ParameterName, 1.5, 1.5));
        Assert.Equal(double.PositiveInfinity, IV.EnsureIsGreaterThan(ParameterName, double.PositiveInfinity, 0));
    }

    [Theory]
    [InlineData(5, 5)]
    [InlineData(4, 5)]
    [InlineData(LargeValue, LargeValue + 1)]
    public void EnsureIsGreaterThan_Long_ThrowsForValuesOutOfRange(long parameterValue, long minimumValue)
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => IV.EnsureIsGreaterThan(ParameterName, parameterValue, minimumValue));
        Assert.Equal(ParameterName, exception.ParamName);
        Assert.StartsWith($"The parameter must be greater than '{minimumValue}'.", exception.Message);
    }

    [Theory]
    [InlineData(4, 5)]
    [InlineData(LargeValue, LargeValue + 1)]
    public void EnsureIsGreaterThanOrEqualTo_Long_ThrowsForValuesOutOfRange(long parameterValue, long minimumValue)
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => IV.EnsureIsGreaterThanOrEqualTo(ParameterName, parameterValue, minimumValue));
        Assert.Equal(ParameterName, exception.ParamName);
        Assert.StartsWith($"The parameter must be greater than or equal to '{minimumValue}'.", exception.Message);
    }

    [Theory]
    [InlineData(5, 5)]
    [InlineData(6, 5)]
    [InlineData(LargeValue + 1, LargeValue)]
    public void EnsureIsLessThan_Long_ThrowsForValuesOutOfRange(long parameterValue, long maximumValue)
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => IV.EnsureIsLessThan(ParameterName, parameterValue, maximumValue));
        Assert.Equal(ParameterName, exception.ParamName);
        Assert.StartsWith($"The parameter must be less than '{maximumValue}'.", exception.Message);
    }

    [Theory]
    [InlineData(6, 5)]
    [InlineData(LargeValue + 1, LargeValue)]
    public void EnsureIsLessThanOrEqualTo_Long_ThrowsForValuesOutOfRange(long parameterValue, long maximumValue)
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => IV.EnsureIsLessThanOrEqualTo(ParameterName, parameterValue, maximumValue));
        Assert.Equal(ParameterName, exception.ParamName);
        Assert.StartsWith($"The parameter must be less than or equal to '{maximumValue}'.", exception.Message);
    }

    [Fact]
    public void NumberValidators_Long_ReturnValidValuesWithoutLosingPrecision()
    {
        Assert.Equal(LargeValue + 1, IV.EnsureIsGreaterThan(ParameterName, LargeValue + 1, LargeValue));
        Assert.Equal(LargeValue + 1, IV.EnsureIsGreaterThanOrEqualTo(ParameterName, LargeValue + 1, LargeValue + 1));
        Assert.Equal(LargeValue, IV.EnsureIsLessThan(ParameterName, LargeValue, LargeValue + 1));
        Assert.Equal(LargeValue + 1, IV.EnsureIsLessThanOrEqualTo(ParameterName, LargeValue + 1, LargeValue + 1));
    }

    [Fact]
    public void NumberValidators_IntegerArgumentsUseLongOverload()
    {
        int value = 5;
        int? nullableValue = 5;

        long result = IV.EnsureIsGreaterThan(ParameterName, value, 2);
        long nullableResult = IV.EnsureIsLessThanOrEqualTo(ParameterName, nullableValue, 5);

        Assert.Equal(5L, result);
        Assert.Equal(5L, nullableResult);
    }

    [Fact]
    public void NumberValidators_IncludeCustomMessage()
    {
        Assert.StartsWith(CustomErrorMessage, Assert.Throws<ArgumentOutOfRangeException>(() => IV.EnsureIsGreaterThan(ParameterName, double.NaN, 0, CustomErrorMessage)).Message);
        Assert.StartsWith(CustomErrorMessage, Assert.Throws<ArgumentOutOfRangeException>(() => IV.EnsureIsLessThan(ParameterName, 5L, 5L, CustomErrorMessage)).Message);
    }
}
