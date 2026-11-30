using AngleSharp.Html.Dom;
using FluentAssertions;
using SAPSec.Core.FeatureFlags;
using SAPSec.Core.Text;
using SAPSec.Test.Common.AngleSharp;
using SAPSec.Test.Common.Builders;
using SAPSec.Test.Common.FluentAssertions;
using SAPSec.Test.Integration.Setup;
using SAPSec.Web.Constants;
using Xunit.Abstractions;

namespace SAPSec.Test.Integration.Tests.Primary;

/// <summary>
/// KS2 progress scores (KS2-PROG-02 school page, KS2-PROG-06 comparison page), with EnableKs2ProgressMeasures on.
/// </summary>
public class Ks2ProgressScoresPageIntegrationTests(
    InMemoryRepositoryIntegrationTestFixture fixture,
    ITestOutputHelper outputHelper) : InMemoryRepositoryIntegrationTests(fixture, outputHelper)
{
    private const string NoProgressScoresMessage = "There are no KS1-KS2 progress scores";

    public override Task DisposeAsync()
    {
        Fixture.FeatureFlagService.ClearOverrides(Flags.EnableKs2ProgressMeasures);
        Fixture.FeatureFlagService.ClearOverrides(Flags.EnableKs2ProgressNumberOfPupils);
        Fixture.FeatureFlagService.ClearOverrides(Flags.EnableAllThroughSchools);
        Fixture.FeatureFlagService.ClearOverrides(Flags.Ks2ProgressUseEarliestYearAsLatest);
        return base.DisposeAsync();
    }

    private void SetupPrimarySchoolWithSimilarSchools(bool allThrough = false)
    {
        Fixture.EstablishmentRepository.SetupEstablishments(
            Build.Establishment("100001", "Test School 1", x => (allThrough ? x.Open().AllThrough() : x.Open().Primary()).InLA("001")),
            Build.Establishment("100002", "Test School 2", x => x.Open().Primary().InLA("002")),
            Build.Establishment("100003", "Test School 3", x => x.Open().Primary().InLA("003")));

        Fixture.SimilarSchoolsPrimaryRepository
            .SetupGroups(Build.PrimaryGroup("100001", ["100002", "100003"]))
            .SetupValues(Build.PrimaryValues(["100001", "100002", "100003"]));

        Fixture.Ks2PerformanceRepository.SetupEstablishmentPerformance(
            Build.Ks2Performance.Establishment("100001", x => x
                .WithProgress("Reading", current: "z", prev: "z", prev2: "-1.84")
                .WithProgress("Writing", current: "z", prev: "z", prev2: "2.06")
                .WithEligiblePupils(current: "30", prev: "28", prev2: "58")
                .WithProgressIncluded("Reading", current: "", prev: "", prev2: "95%")
                .WithProgressIncluded("Writing", current: "", prev: "", prev2: "88%")),
            Build.Ks2Performance.Establishment("100002", x => x
                .WithProgress("Reading", current: "z", prev: "z", prev2: "3.0")
                .WithEligiblePupils(current: "45", prev: "44", prev2: "43")),
            Build.Ks2Performance.Establishment("100003", x => x
                .WithProgress("Reading", current: "z", prev: "z", prev2: "-2.0")));

        Fixture.Ks2PerformanceRepository.SetupLAPerformance(
            Build.Ks2Performance.LA("001", x => x.WithProgress("Reading", current: "z", prev: "z", prev2: "-0.46")));

        Fixture.Ks2PerformanceRepository.SetupEnglandPerformance(
            Build.Ks2Performance.England(x => x.WithProgress("Reading", current: "z", prev: "z", prev2: "0.04")));
    }

    // ---------- School page ----------

    [Fact]
    public async Task SchoolPage_ProgressScoresAreTheFirstMeasure_AndReplaceTheMessage()
    {
        SetupPrimarySchoolWithSimilarSchools();

        var page = await Fixture.RequestPageAsync(Routes.PrimarySchool("100001").KS2);

        var firstHeading = page.QuerySelector(".app-measure-section h2");
        firstHeading!.TrimmedTextContent().Should().Be("Progress scores in reading, writing and maths");
        page.ElementWithTestIdShouldExist("progress-rwm-heading");
        page.QuerySelector(".app-measure-message-panel").Should().BeNull();
        page.Source.Text.Should().NotContain(NoProgressScoresMessage);
    }

    [Fact]
    public async Task SchoolPage_DetailsComponent_IsCollapsedAndLinksOpenInANewTab()
    {
        SetupPrimarySchoolWithSimilarSchools();

        var page = await Fixture.RequestPageAsync(Routes.PrimarySchool("100001").KS2);

        var details = page.ElementWithTestIdShouldExist("progress-rwm-details");
        details.TagName.Should().BeEquivalentTo("details");
        details.HasAttribute("open").Should().BeFalse();
        details.QuerySelector("summary")!.TrimmedTextContent()
            .Should().Be("Information about progress scores in reading, writing and maths");
        details.QuerySelectorAll("li").Select(li => li.TrimmedTextContent()).Should().Equal(
            "0 means pupils made about the same progress as similar pupils across England.",
            "A positive score means pupils made more progress.",
            "A negative score means pupils made less progress.");
        details.QuerySelectorAll("h3").Select(h => h.TrimmedTextContent()).Should().Equal(
            "How the number of pupils affects the score",
            "Further information on progress measures");

        var technicalGuidance = page.ElementWithTestIdShouldExist<IHtmlAnchorElement>("progress-rwm-technical-guidance-link");
        technicalGuidance.Href.Should().Be("https://www.gov.uk/government/publications/primary-school-accountability");
        technicalGuidance.Target.Should().Be("_blank");
        technicalGuidance.TrimmedTextContent().Should().Be("Technical guidance on primary school accountability measures guidance (opens in new tab)");

        var ees = page.ElementWithTestIdShouldExist<IHtmlAnchorElement>("progress-rwm-ees-link");
        ees.Href.Should().Be("https://explore-education-statistics.service.gov.uk/");
        ees.Target.Should().Be("_blank");
    }

    [Fact]
    public async Task SchoolPage_SubjectFilter_DefaultsToReadingWithOptionsInOrder()
    {
        SetupPrimarySchoolWithSimilarSchools();

        var page = await Fixture.RequestPageAsync(Routes.PrimarySchool("100001").KS2);

        var select = page.ElementWithTestIdShouldExist<IHtmlSelectElement>("progress-subject-filter");
        select.Options.Select(o => o.TrimmedTextContent()).Should().Equal("Reading", "Writing", "Maths");
        select.Options.Single(o => o.IsSelected).TrimmedTextContent().Should().Be("Reading");
        page.QuerySelector("label[for='progress-subject-select']")!.TrimmedTextContent().Should().Be("Subject");
    }

    [Fact]
    public async Task SchoolPage_Tabs_ChartsTableAndTopPerformers()
    {
        SetupPrimarySchoolWithSimilarSchools();

        var page = await Fixture.RequestPageAsync(Routes.PrimarySchool("100001").KS2);

        page.ElementWithTestIdShouldExist("progress-tabs").ChildTrimmedTextContent()
            .Should().Equal("Charts", "Table", "Top performers");
    }

    [Fact]
    public async Task SchoolPage_NoSimilarSchools_HasNoTopPerformersTab()
    {
        Fixture.EstablishmentRepository.SetupEstablishments(
            Build.Establishment("100001", "Test School 1", x => x.Open().Primary().InLA("001")));

        var page = await Fixture.RequestPageAsync(Routes.PrimarySchool("100001").KS2);

        page.ElementWithTestIdShouldExist("progress-tabs").ChildTrimmedTextContent()
            .Should().Equal("Charts", "Table");
    }

    [Fact]
    public async Task SchoolPage_Table_ShowsScoresTo1DecimalPlace()
    {
        SetupPrimarySchoolWithSimilarSchools();

        var page = await Fixture.RequestPageAsync(Routes.PrimarySchool("100001").KS2);

        page.ElementWithTestIdShouldExist<IHtmlTableElement>("progress-table-view-table").ShouldHaveRows(
            ["School(s)", "2022 to 2023", "2023 to 2024", "2024 to 2025"],
            ["Test School 1", "-1.8", "No available data", "No available data"],
            ["Similar schools average", "0.5", "No available data", "No available data"],
            ["Local authority schools average", "-0.5", "No available data", "No available data"],
            ["Schools in England average", "0.0", "No available data", "No available data"]);
    }

    [Fact]
    public async Task SchoolPage_WritingFilter_UpdatesTheProgressScoresOnly()
    {
        SetupPrimarySchoolWithSimilarSchools();

        var page = await Fixture.RequestPageAsync($"{Routes.PrimarySchool("100001").KS2}?progress-subject=w");

        var table = page.ElementWithTestIdShouldExist<IHtmlTableElement>("progress-table-view-table");
        table.Rows[1].Cells.Select(c => c.TrimmedTextContent()).Skip(1).First().Should().Be("2.1");

        // Other KS2 measures keep their own default filters.
        page.ElementWithTestIdShouldExist<IHtmlSelectElement>("expected-rwm-subject-filter")
            .Options.Single(o => o.IsSelected).TrimmedTextContent().Should().Be("Reading, writing and maths");
    }

    [Fact]
    public async Task SchoolPage_NumberOfPupils_UnderEachViewForTheSchoolAndTopPerformers()
    {
        SetupPrimarySchoolWithSimilarSchools();

        var page = await Fixture.RequestPageAsync(Routes.PrimarySchool("100001").KS2);

        foreach (var id in new[] { "progress-current-year-number-of-pupils", "progress-year-by-year-number-of-pupils", "progress-table-number-of-pupils", "progress-top-performers-number-of-pupils" })
        {
            var details = page.ElementWithTestIdShouldExist(id);
            details.HasAttribute("open").Should().BeFalse();
        }

        page.ElementWithTestIdShouldExist<IHtmlTableElement>("progress-table-number-of-pupils-table").ShouldHaveRows(
            ["School(s)", "Pupils", "2022 to 2023", "2023 to 2024", "2024 to 2025"],
            ["Test School 1", "Eligible pupils at school", "58", "28", "30"],
            ["Proportion of pupils included in the measure", "95%", "No available data", "No available data"]);

        // Top performers are listed in rank order (latest year has no scores, so only those with data).
        page.ElementWithTestIdShouldExist("progress-top-performers-number-of-pupils")
            .QuerySelectorAll("tbody th[scope='rowgroup']").Select(th => th.TrimmedTextContent())
            .Should().Equal(page.ElementWithTestIdShouldExist<IHtmlTableElement>("progress-top-performers-table")
                .QuerySelectorAll("tbody th").Select(th => th.TrimmedTextContent()));
    }

    [Fact]
    public async Task SchoolPage_NumberOfPupils_ProportionFollowsTheSubjectFilter()
    {
        SetupPrimarySchoolWithSimilarSchools();

        var page = await Fixture.RequestPageAsync($"{Routes.PrimarySchool("100001").KS2}?progress-subject=w");

        page.ElementWithTestIdShouldExist<IHtmlTableElement>("progress-table-number-of-pupils-table").ShouldHaveRows(
            ["School(s)", "Pupils", "2022 to 2023", "2023 to 2024", "2024 to 2025"],
            ["Test School 1", "Eligible pupils at school", "58", "28", "30"],
            ["Proportion of pupils included in the measure", "88%", "No available data", "No available data"]);
    }

    [Fact]
    public async Task SchoolPage_NumberOfPupilsFlagOff_HasNoNumberOfPupils()
    {
        Fixture.FeatureFlagService.Override(Flags.EnableKs2ProgressNumberOfPupils, false);
        SetupPrimarySchoolWithSimilarSchools();

        var page = await Fixture.RequestPageAsync(Routes.PrimarySchool("100001").KS2);

        page.ElementWithTestIdShouldExist("progress-rwm-heading");
        page.QuerySelector("details.app-number-of-pupils").Should().BeNull();
    }

    [Fact]
    public async Task SchoolPage_ProgressFlagOff_ShowsTheMessageAndNoProgressMeasure()
    {
        Fixture.FeatureFlagService.Override(Flags.EnableKs2ProgressMeasures, false);
        SetupPrimarySchoolWithSimilarSchools();

        var page = await Fixture.RequestPageAsync(Routes.PrimarySchool("100001").KS2);

        page.QuerySelector(".app-measure-message-panel")!.TrimmedTextContent().Should().Contain(NoProgressScoresMessage);
        page.QuerySelector("[data-testid='progress-tabs']").Should().BeNull();
        page.QuerySelector("details.app-number-of-pupils").Should().BeNull();
    }

    [Fact]
    public async Task AllThroughSchoolPage_ShowsProgressScores()
    {
        Fixture.FeatureFlagService.Override(Flags.EnableAllThroughSchools, true);
        SetupPrimarySchoolWithSimilarSchools(allThrough: true);

        var page = await Fixture.RequestPageAsync(Routes.AllThroughSchool("100001").KS2);

        page.ElementWithTestIdShouldExist("progress-rwm-heading").TrimmedTextContent()
            .Should().Be("Progress scores in reading, writing and maths");
        page.ElementWithTestIdShouldExist("progress-tabs").ChildTrimmedTextContent()
            .Should().Equal("Charts", "Table", "Top performers");
        page.Source.Text.Should().NotContain(NoProgressScoresMessage);
    }

    // ---------- Testing only: 2022 to 2023 scores shown as the latest year ----------

    [Fact]
    public async Task SchoolPage_UseEarliestYearAsLatest_ShowsThe2022To2023ScoresAsTheLatestYear()
    {
        Fixture.FeatureFlagService.Override(Flags.Ks2ProgressUseEarliestYearAsLatest, true);
        SetupPrimarySchoolWithSimilarSchools();

        var page = await Fixture.RequestPageAsync(Routes.PrimarySchool("100001").KS2);

        // Year labels are unchanged; the latest-year column repeats the 2022 to 2023 scores.
        page.ElementWithTestIdShouldExist<IHtmlTableElement>("progress-table-view-table").ShouldHaveRows(
            ["School(s)", "2022 to 2023", "2023 to 2024", "2024 to 2025"],
            ["Test School 1", "-1.8", "No available data", "-1.8"],
            ["Similar schools average", "0.5", "No available data", "0.5"],
            ["Local authority schools average", "-0.5", "No available data", "-0.5"],
            ["Schools in England average", "0.0", "No available data", "0.0"]);

        page.ElementWithTestIdShouldExist<IHtmlTableElement>("progress-top-performers-table")
            .QuerySelectorAll("tbody tr").Should().HaveCount(3);
    }

    [Fact]
    public async Task ComparisonPage_UseEarliestYearAsLatest_ShowsThe2022To2023ScoresAsTheLatestYear()
    {
        Fixture.FeatureFlagService.Override(Flags.Ks2ProgressUseEarliestYearAsLatest, true);
        SetupPrimarySchoolWithSimilarSchools();

        var page = await Fixture.RequestPageAsync(Routes.PrimarySchool("100001").Comparison("100002").Ks2);

        page.ElementWithTestIdShouldExist<IHtmlTableElement>("progress-table-view-table").ShouldHaveRows(
            ["School(s)", "2022 to 2023", "2023 to 2024", "2024 to 2025"],
            ["Test School 1", "-1.8", "No available data", "-1.8"],
            ["Test School 2", "3.0", "No available data", "3.0"],
            ["Schools in England average", "0.0", "No available data", "0.0"]);
    }

    private void SetupPupilCharacteristicScores()
    {
        Fixture.Ks2PerformanceRepository.SetupEstablishmentPerformance(
            Build.Ks2Performance.Establishment("100001", x => x
                .WithProgress("Writing", current: "0.9")
                .WithProgressFor("Writing", "Boy", current: "-1.26", prev: "", prev2: "2")
                .WithProgressFor("Maths", "Grl", current: "4.04")
                .WithProgressFor("Reading", "NMo", current: "1.5")),
            Build.Ks2Performance.Establishment("100002", x => x
                .WithProgressFor("Writing", "Boy", current: "3")
                .WithProgressFor("Maths", "Grl", current: "-0.5")
                .WithProgressFor("Reading", "NMo", current: "2.5")),
            Build.Ks2Performance.Establishment("100003", x => x
                .WithProgressFor("Writing", "Boy", current: "1")));

        Fixture.Ks2PerformanceRepository.SetupLAPerformance(
            Build.Ks2Performance.LA("001", x => x
                .WithProgressFor("Writing", "Boy", current: "-0.44")
                .WithProgressFor("Reading", "NMo", current: "0.7")));

        Fixture.Ks2PerformanceRepository.SetupEnglandPerformance(
            Build.Ks2Performance.England(x => x
                .WithProgressFor("Writing", "Boy", current: "-0.02")
                .WithProgressFor("Maths", "Grl", current: "0.1")
                .WithProgressFor("Reading", "NMo", current: "0.3")));
    }

    [Fact]
    public async Task SchoolPage_PupilCharacteristicFilter_DefaultsToAllPupilsWithOptionsInOrderAfterSubject()
    {
        SetupPrimarySchoolWithSimilarSchools();

        var page = await Fixture.RequestPageAsync(Routes.PrimarySchool("100001").KS2);

        var select = page.ElementWithTestIdShouldExist<IHtmlSelectElement>("progress-characteristic-filter");
        select.Options.Select(o => o.TrimmedTextContent()).Should().Equal(
            "All pupils",
            "Boys",
            "Girls",
            "Disadvantaged pupils",
            "Non-disadvantaged pupils",
            "English as an additional language",
            "Non-mobile pupils",
            "Pupils with high prior attainment",
            "Pupils with medium prior attainment",
            "Pupils with low prior attainment");
        select.Options.Single(o => o.IsSelected).TrimmedTextContent().Should().Be("All pupils");
        page.QuerySelector("label[for='progress-characteristic-select']")!.TrimmedTextContent().Should().Be("Pupil characteristic");

        // Same filter row as Subject, to its right.
        var section = page.QuerySelector("section[aria-labelledby='progress-rwm-heading']")!;
        section.QuerySelectorAll(".app-measure-filter-row select").Select(x => x.GetAttribute("name"))
            .Should().Equal("progress-subject", "progress-characteristic");
    }

    [Fact]
    public async Task SchoolPage_WritingAndBoys_UpdatesTheProgressScoresOnly()
    {
        SetupPrimarySchoolWithSimilarSchools();
        SetupPupilCharacteristicScores();

        var page = await Fixture.RequestPageAsync($"{Routes.PrimarySchool("100001").KS2}?progress-subject=w&progress-characteristic=boy");

        page.ElementWithTestIdShouldExist<IHtmlTableElement>("progress-table-view-table").ShouldHaveRows(
            ["School(s)", "2022 to 2023", "2023 to 2024", "2024 to 2025"],
            ["Test School 1", "2.0", "No available data", "-1.3"],
            ["Similar schools average", "No available data", "No available data", "2.0"],
            ["Local authority schools average", "No available data", "No available data", "-0.4"],
            ["Schools in England average", "No available data", "No available data", "0.0"]);

        page.ElementWithTestIdShouldExist<IHtmlSelectElement>("progress-characteristic-filter")
            .Options.Single(o => o.IsSelected).TrimmedTextContent().Should().Be("Boys");

        // Other KS2 measures keep their own default pupil characteristic.
        page.ElementWithTestIdShouldExist<IHtmlSelectElement>("expected-rwm-characteristic-filter")
            .Options.Single(o => o.IsSelected).TrimmedTextContent().Should().Be("All pupils");
    }

    [Fact]
    public async Task SchoolPage_NonMobile_LocalAuthorityAndEnglandShowNoAvailableData()
    {
        SetupPrimarySchoolWithSimilarSchools();
        SetupPupilCharacteristicScores();

        var page = await Fixture.RequestPageAsync($"{Routes.PrimarySchool("100001").KS2}?progress-characteristic=nmo");

        page.ElementWithTestIdShouldExist<IHtmlTableElement>("progress-table-view-table").ShouldHaveRows(
            ["School(s)", "2022 to 2023", "2023 to 2024", "2024 to 2025"],
            ["Test School 1", "No available data", "No available data", "1.5"],
            ["Similar schools average", "No available data", "No available data", "2.5"],
            ["Local authority schools average", "No available data", "No available data", "No available data"],
            ["Schools in England average", "No available data", "No available data", "No available data"]);
    }

    // ---------- Comparing to page ----------

    [Fact]
    public async Task ComparisonPage_MathsAndGirls_ShowsScoresForBothSchoolsAndEngland()
    {
        SetupPrimarySchoolWithSimilarSchools();
        SetupPupilCharacteristicScores();

        var page = await Fixture.RequestPageAsync($"{Routes.PrimarySchool("100001").Comparison("100002").Ks2}?progress-subject=m&progress-characteristic=grl");

        page.ElementWithTestIdShouldExist<IHtmlSelectElement>("progress-characteristic-filter")
            .Options.Single(o => o.IsSelected).TrimmedTextContent().Should().Be("Girls");
        page.ElementWithTestIdShouldExist<IHtmlTableElement>("progress-table-view-table").ShouldHaveRows(
            ["School(s)", "2022 to 2023", "2023 to 2024", "2024 to 2025"],
            ["Test School 1", "No available data", "No available data", "4.0"],
            ["Test School 2", "No available data", "No available data", "-0.5"],
            ["Schools in England average", "No available data", "No available data", "0.1"]);
    }

    [Fact]
    public async Task ComparisonPage_NonMobile_EnglandShowsNoAvailableData()
    {
        SetupPrimarySchoolWithSimilarSchools();
        SetupPupilCharacteristicScores();

        var page = await Fixture.RequestPageAsync($"{Routes.PrimarySchool("100001").Comparison("100002").Ks2}?progress-characteristic=nmo");

        page.ElementWithTestIdShouldExist<IHtmlTableElement>("progress-table-view-table").ShouldHaveRows(
            ["School(s)", "2022 to 2023", "2023 to 2024", "2024 to 2025"],
            ["Test School 1", "No available data", "No available data", "1.5"],
            ["Test School 2", "No available data", "No available data", "2.5"],
            ["Schools in England average", "No available data", "No available data", "No available data"]);
    }


    [Fact]
    public async Task ComparisonPage_ShowsProgressScoresForBothSchoolsAndEngland()
    {
        SetupPrimarySchoolWithSimilarSchools();

        var page = await Fixture.RequestPageAsync(Routes.PrimarySchool("100001").Comparison("100002").Ks2);

        page.QuerySelector(".app-measure-section h2")!.TrimmedTextContent()
            .Should().Be("Progress scores in reading, writing and maths");
        page.Source.Text.Should().NotContain(NoProgressScoresMessage);
        page.ElementWithTestIdShouldExist("progress-tabs").ChildTrimmedTextContent()
            .Should().Equal("Charts", "Table");

        page.ElementWithTestIdShouldExist<IHtmlTableElement>("progress-table-view-table").ShouldHaveRows(
            ["School(s)", "2022 to 2023", "2023 to 2024", "2024 to 2025"],
            ["Test School 1", "-1.8", "No available data", "No available data"],
            ["Test School 2", "3.0", "No available data", "No available data"],
            ["Schools in England average", "0.0", "No available data", "No available data"]);
    }

    [Fact]
    public async Task ComparisonPage_NumberOfPupils_ForBothSchools()
    {
        SetupPrimarySchoolWithSimilarSchools();

        var page = await Fixture.RequestPageAsync(Routes.PrimarySchool("100001").Comparison("100002").Ks2);

        page.QuerySelector("[data-testid='progress-top-performers-number-of-pupils']").Should().BeNull();
        page.ElementWithTestIdShouldExist("progress-current-year-number-of-pupils")
            .QuerySelectorAll("tbody th[scope='rowgroup']").Select(th => th.TrimmedTextContent())
            .Should().Equal("Test School 1", "Test School 2");
    }

    [Fact]
    public async Task ComparisonPage_ProgressFlagOff_ShowsTheMessage()
    {
        Fixture.FeatureFlagService.Override(Flags.EnableKs2ProgressMeasures, false);
        SetupPrimarySchoolWithSimilarSchools();

        var page = await Fixture.RequestPageAsync(Routes.PrimarySchool("100001").Comparison("100002").Ks2);

        page.QuerySelector(".app-measure-message-panel")!.TrimmedTextContent().Should().Contain(NoProgressScoresMessage);
        page.QuerySelector("[data-testid='progress-tabs']").Should().BeNull();
    }

    [Fact]
    public async Task AllThroughComparisonPage_ShowsProgressScores()
    {
        Fixture.FeatureFlagService.Override(Flags.EnableAllThroughSchools, true);
        SetupPrimarySchoolWithSimilarSchools(allThrough: true);

        var page = await Fixture.RequestPageAsync(Routes.AllThroughSchool("100001").PrimaryComparison("100002").Ks2);

        page.ElementWithTestIdShouldExist("progress-rwm-heading");
        page.ElementWithTestIdShouldExist("progress-tabs").ChildTrimmedTextContent()
            .Should().Equal("Charts", "Table");
    }
}
