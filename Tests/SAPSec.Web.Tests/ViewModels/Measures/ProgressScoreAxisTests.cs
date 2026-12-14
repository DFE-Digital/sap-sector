using FluentAssertions;
using SAPSec.Web.ViewModels.Measures;

namespace SAPSec.Web.Tests.ViewModels.Measures;

public class ProgressScoreAxisTests
{
    [Fact]
    public void For_NoScores_IsMinusOneToOne()
    {
        ProgressScoreAxis.For([null, 0m]).Should().Be((-1m, 0.5m, 1m));
    }

    [Fact]
    public void For_AllPositive_StartsAtZero()
    {
        ProgressScoreAxis.For([1.2m, 3m, null]).Should().Be((0m, 0.5m, 3m));
    }

    [Fact]
    public void For_LowestScoreNextToTheAxisMinimum_AddsAStepOfSpaceForTheLabel()
    {
        // -0.95 would otherwise sit right on a -1 minimum, leaving no room for its "-1.0" label.
        ProgressScoreAxis.For([4.2m, 0m, -0.95m, 0m]).Should().Be((-2m, 1m, 5m));
    }

    [Fact]
    public void For_LowestScoreOnAGridline_AddsAStepOfSpaceForTheLabel()
    {
        ProgressScoreAxis.For([-3m, 2m]).Should().Be((-4m, 1m, 2m));
    }

    [Fact]
    public void For_SmallNegativeScore_StillGetsAStepOfSpaceForTheLabel()
    {
        ProgressScoreAxis.For([4.2m, -0.4m]).Should().Be((-2m, 1m, 5m));
    }
}
