using Moq;
using SAPSec.Core.FeatureFlags;
using SAPSec.Core.Features.SchoolSearch;
using SAPSec.Data.Dto;
using SAPSec.Data.Repositories;
using SAPSec.Test.Common.Time;

namespace SAPSec.Core.Tests.Features.SchoolSearch;

public class SchoolSearchServiceTests
{
    private readonly Mock<ISchoolSearchIndexReader> _indexReaderMock = new();
    private readonly Mock<IEstablishmentRepository> _establishmentRepositoryMock = new();
    private readonly Mock<IFeatureFlagService> _featureFlagServiceMock = new();
    private readonly MockCurrentTimeProvider _timeProvider = new();
    private readonly SchoolSearchService _sut;

    public SchoolSearchServiceTests()
    {
        _featureFlagServiceMock
            .Setup(x => x.IsEnabledAsync(Flags.EnablePrimarySchools))
            .ReturnsAsync(false);
        _featureFlagServiceMock
            .Setup(x => x.IsEnabledAsync(Flags.EnableAllThroughSchools))
            .ReturnsAsync(false);

        _sut = new SchoolSearchService(
            _indexReaderMock.Object,
            _establishmentRepositoryMock.Object,
            _featureFlagServiceMock.Object,
            _timeProvider);
    }

    [Theory]
    [InlineData("123456", "123456")]
    [InlineData("10000001", "10000001")]
    [InlineData("123/456", "123456")]
    [InlineData(@"123\456", "123456")]
    [InlineData(" 123456 ", "123456")]
    public async Task SearchByNumberAsync_WithSupportedNumberFormat_SearchesRepository(string input, string expectedNumber)
    {
        var establishment = new Establishment { URN = "123456", PhaseOfEducationName = "Secondary" };
        _establishmentRepositoryMock
            .Setup(x => x.GetEstablishmentByAnyNumberAsync(expectedNumber))
            .ReturnsAsync(establishment);

        var result = await _sut.SearchByNumberAsync(input);

        result.Should().Be(establishment);
        _establishmentRepositoryMock.Verify(x => x.GetEstablishmentByAnyNumberAsync(expectedNumber), Times.Once);
    }

    [Fact]
    public async Task SearchByNumberAsync_WithSchoolName_DoesNotSearchRepository()
    {
        var result = await _sut.SearchByNumberAsync("Test school");

        result.Should().BeNull();
        _establishmentRepositoryMock.Verify(x => x.GetEstablishmentByAnyNumberAsync(It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task SearchByNumberAsync_WithPrimarySchoolAndFeatureDisabled_ReturnsNull()
    {
        _establishmentRepositoryMock
            .Setup(x => x.GetEstablishmentByAnyNumberAsync("123456"))
            .ReturnsAsync(new Establishment { URN = "123456", PhaseOfEducationName = "Primary" });

        var result = await _sut.SearchByNumberAsync("123456");

        result.Should().BeNull();
    }

    [Fact]
    public async Task SearchByNumberAsync_WithNonPrimaryOrSecondarySchool_ReturnsNull()
    {
        _establishmentRepositoryMock
            .Setup(x => x.GetEstablishmentByAnyNumberAsync("123456"))
            .ReturnsAsync(new Establishment { URN = "123456", PhaseOfEducationName = "Nursery" });

        var result = await _sut.SearchByNumberAsync("123456");

        result.Should().BeNull();
    }

    [Fact]
    public async Task SearchByNumberAsync_WithPrimarySchoolAndFeatureEnabled_ReturnsSchool()
    {
        var establishment = new Establishment
        {
            URN = "123456",
            PhaseOfEducationName = "Primary",
            EstablishmentStatusId = "1"
        };
        _featureFlagServiceMock
            .Setup(x => x.IsEnabledAsync(Flags.EnablePrimarySchools))
            .ReturnsAsync(true);
        _establishmentRepositoryMock
            .Setup(x => x.GetEstablishmentByAnyNumberAsync("123456"))
            .ReturnsAsync(establishment);

        var result = await _sut.SearchByNumberAsync("123456");

        result.Should().Be(establishment);
    }

    [Fact]
    public async Task SearchByNumberAsync_WithAllThroughSchoolAndAllThroughFeatureEnabled_ReturnsSchool()
    {
        var establishment = new Establishment
        {
            URN = "123456",
            PhaseOfEducationName = "All-through",
            EstablishmentStatusId = "1"
        };
        _featureFlagServiceMock
            .Setup(x => x.IsEnabledAsync(Flags.EnableAllThroughSchools))
            .ReturnsAsync(true);
        _establishmentRepositoryMock
            .Setup(x => x.GetEstablishmentByAnyNumberAsync("123456"))
            .ReturnsAsync(establishment);

        var result = await _sut.SearchByNumberAsync("123456");

        result.Should().Be(establishment);
    }

    [Fact]
    public async Task SearchByNumberAsync_WithAllThroughSchoolAndOnlyPrimaryFeatureEnabled_ReturnsNull()
    {
        var establishment = new Establishment
        {
            URN = "123456",
            PhaseOfEducationName = "All-through",
            EstablishmentStatusId = "1"
        };
        _featureFlagServiceMock
            .Setup(x => x.IsEnabledAsync(Flags.EnablePrimarySchools))
            .ReturnsAsync(true);
        _establishmentRepositoryMock
            .Setup(x => x.GetEstablishmentByAnyNumberAsync("123456"))
            .ReturnsAsync(establishment);

        var result = await _sut.SearchByNumberAsync("123456");

        result.Should().BeNull();
    }

    [Fact]
    public async Task SearchByNumberAsync_WithSecondarySchoolAndMissingStatus_ReturnsSchool()
    {
        var establishment = new Establishment { URN = "123456", PhaseOfEducationId = "4", PhaseOfEducationName = "Secondary" };
        _establishmentRepositoryMock
            .Setup(x => x.GetEstablishmentByAnyNumberAsync("123456"))
            .ReturnsAsync(establishment);

        var result = await _sut.SearchByNumberAsync("123456");

        result.Should().Be(establishment);
    }

    [Fact]
    public async Task SearchByNumberAsync_WithPrimarySchoolAndEstablishmentStatus_ReturnsSchool()
    {
        var establishment = new Establishment
        {
            URN = "123456",
            PhaseOfEducationId = "2",
            PhaseOfEducationName = "Primary",
            EstablishmentStatusId = "1"
        };
        _featureFlagServiceMock
            .Setup(x => x.IsEnabledAsync(Flags.EnablePrimarySchools))
            .ReturnsAsync(true);
        _establishmentRepositoryMock
            .Setup(x => x.GetEstablishmentByAnyNumberAsync("123456"))
            .ReturnsAsync(establishment);

        var result = await _sut.SearchByNumberAsync("123456");

        result.Should().Be(establishment);
    }

    [Fact]
    public async Task SearchByNumberAsync_WithProposedToOpenStatus_ReturnsNull()
    {
        _establishmentRepositoryMock
            .Setup(x => x.GetEstablishmentByAnyNumberAsync("123456"))
            .ReturnsAsync(new Establishment { URN = "123456", PhaseOfEducationName = "Secondary", EstablishmentStatusId = "4" });

        var result = await _sut.SearchByNumberAsync("123456");

        result.Should().BeNull();
    }

    [Fact]
    public async Task SearchByNumberAsync_WithSecondarySchoolAndProposedToOpenStatus_WhenPrimaryFeatureEnabled_ReturnsNull()
    {
        _featureFlagServiceMock
            .Setup(x => x.IsEnabledAsync(Flags.EnablePrimarySchools))
            .ReturnsAsync(true);
        _establishmentRepositoryMock
            .Setup(x => x.GetEstablishmentByAnyNumberAsync("123456"))
            .ReturnsAsync(new Establishment
            {
                URN = "123456",
                PhaseOfEducationName = "Secondary",
                EstablishmentStatusId = "4"
            });

        var result = await _sut.SearchByNumberAsync("123456");

        result.Should().BeNull();
    }

    [Fact]
    public async Task SearchByNumberAsync_WithClosedSchoolWithinEligibilityWindow_ReturnsSchool()
    {
        var recentCloseDate = DateTime.UtcNow.AddYears(-1).ToString("dd-MM-yyyy");

        _establishmentRepositoryMock
            .Setup(x => x.GetEstablishmentByAnyNumberAsync("123456"))
            .ReturnsAsync(new Establishment
            {
                URN = "123456",
                PhaseOfEducationName = "Secondary",
                EstablishmentStatusId = "2",
                CloseDate = recentCloseDate
            });

        var result = await _sut.SearchByNumberAsync("123456");

        result.Should().NotBeNull();
        result!.URN.Should().Be("123456");
    }

    [Fact]
    public async Task SearchByNumberAsync_WithClosedSchoolBeyondEligibilityWindow_ReturnsNull()
    {
        var longAgoCloseDate = DateTime.UtcNow.AddYears(-5).ToString("dd-MM-yyyy");

        _establishmentRepositoryMock
            .Setup(x => x.GetEstablishmentByAnyNumberAsync("123456"))
            .ReturnsAsync(new Establishment
            {
                URN = "123456",
                PhaseOfEducationName = "Secondary",
                EstablishmentStatusId = "2",
                CloseDate = longAgoCloseDate
            });

        var result = await _sut.SearchByNumberAsync("123456");

        result.Should().BeNull();
    }

    //new
    [Fact]
    public async Task SearchAsync_UsesSearchMaxResultsAndCapsResultsAtSearchReturnLimit()
    {
        var searchResults = Enumerable.Range(100000, 1010)
            .Select(urn => (urn, resultText: $"School {urn}"))
            .ToArray();

        _indexReaderMock
            .Setup(x => x.SearchAsync("school", It.IsAny<int>()))
            .ReturnsAsync(searchResults);
        _establishmentRepositoryMock
            .Setup(x => x.GetEstablishmentsAsync(It.IsAny<IEnumerable<string>>()))
            .ReturnsAsync(searchResults.Select(x => new Establishment
            {
                URN = x.urn.ToString(),
                EstablishmentName = x.resultText,
                PhaseOfEducationName = "Secondary",
                EstablishmentStatusId = "1"
            }).ToArray());

        var results = await _sut.SearchAsync("school");

        results.Should().HaveCount(1000);

        _indexReaderMock.Verify(x => x.SearchAsync("school", 1000), Times.Once);
    }

    [Fact]
    public async Task SearchAsync_FiltersOutPrimarySchools_WhenFeatureDisabled()
    {
        _indexReaderMock
            .Setup(x => x.SearchAsync("school", It.IsAny<int>()))
            .ReturnsAsync([(1, "Primary School"), (2, "Secondary School")]);
        _establishmentRepositoryMock
            .Setup(x => x.GetEstablishmentsAsync(It.IsAny<IEnumerable<string>>()))
            .ReturnsAsync([
                new Establishment { URN = "1", EstablishmentName = "Primary School", PhaseOfEducationName = "Primary", EstablishmentStatusId = "1" },
                new Establishment { URN = "2", EstablishmentName = "Secondary School", PhaseOfEducationName = "Secondary", EstablishmentStatusId = "1" }
            ]);

        var results = await _sut.SearchAsync("school");

        results.Should().ContainSingle();
        results[0].URN.Should().Be("2");
    }

    [Fact]
    public async Task SearchAsync_IncludesAllThroughSchools_WhenAllThroughFeatureEnabled()
    {
        _featureFlagServiceMock
            .Setup(x => x.IsEnabledAsync(Flags.EnableAllThroughSchools))
            .ReturnsAsync(true);
        _indexReaderMock
            .Setup(x => x.SearchAsync("school", It.IsAny<int>()))
            .ReturnsAsync([(1, "All-through School"), (2, "Secondary School")]);
        _establishmentRepositoryMock
            .Setup(x => x.GetEstablishmentsAsync(It.IsAny<IEnumerable<string>>()))
            .ReturnsAsync([
                new Establishment { URN = "1", EstablishmentName = "All-through School", PhaseOfEducationName = "All-through", EstablishmentStatusId = "1" },
                new Establishment { URN = "2", EstablishmentName = "Secondary School", PhaseOfEducationName = "Secondary", EstablishmentStatusId = "1" }
            ]);

        var results = await _sut.SearchAsync("school");

        results.Should().HaveCount(2);
        results.Select(x => x.URN).Should().Contain(["1", "2"]);
    }

    [Fact]
    public async Task SearchAsync_ExcludesAllThroughSchools_WhenPrimaryFeatureEnabledAndAllThroughFeatureDisabled()
    {
        _featureFlagServiceMock
            .Setup(x => x.IsEnabledAsync(Flags.EnablePrimarySchools))
            .ReturnsAsync(true);
        _indexReaderMock
            .Setup(x => x.SearchAsync("school", It.IsAny<int>()))
            .ReturnsAsync([(1, "Primary School"), (2, "All-through School")]);
        _establishmentRepositoryMock
            .Setup(x => x.GetEstablishmentsAsync(It.IsAny<IEnumerable<string>>()))
            .ReturnsAsync([
                new Establishment { URN = "1", EstablishmentName = "Primary School", PhaseOfEducationId = "2", PhaseOfEducationName = "Primary", EstablishmentStatusId = "1" },
                new Establishment { URN = "2", EstablishmentName = "All-through School", PhaseOfEducationId = "7", PhaseOfEducationName = "All-through", EstablishmentStatusId = "1" }
            ]);

        var results = await _sut.SearchAsync("school");

        results.Should().ContainSingle();
        results[0].URN.Should().Be("1");
    }

    [Fact]
    public async Task SearchAsync_IncludesPrimarySecondaryAndAllThroughSchools_WhenBothFeaturesEnabled()
    {
        _featureFlagServiceMock
            .Setup(x => x.IsEnabledAsync(Flags.EnablePrimarySchools))
            .ReturnsAsync(true);
        _featureFlagServiceMock
            .Setup(x => x.IsEnabledAsync(Flags.EnableAllThroughSchools))
            .ReturnsAsync(true);
        _indexReaderMock
            .Setup(x => x.SearchAsync("school", It.IsAny<int>()))
            .ReturnsAsync([(1, "Primary School"), (2, "Secondary School"), (3, "All-through School")]);
        _establishmentRepositoryMock
            .Setup(x => x.GetEstablishmentsAsync(It.IsAny<IEnumerable<string>>()))
            .ReturnsAsync([
                new Establishment { URN = "1", EstablishmentName = "Primary School", PhaseOfEducationId = "2", PhaseOfEducationName = "Primary", EstablishmentStatusId = "1" },
                new Establishment { URN = "2", EstablishmentName = "Secondary School", PhaseOfEducationId = "4", PhaseOfEducationName = "Secondary", EstablishmentStatusId = "1" },
                new Establishment { URN = "3", EstablishmentName = "All-through School", PhaseOfEducationId = "7", PhaseOfEducationName = "All-through", EstablishmentStatusId = "1" }
            ]);

        var results = await _sut.SearchAsync("school");

        results.Should().HaveCount(3);
        results.Select(x => x.URN).Should().Contain(["1", "2", "3"]);
    }

    [Fact]
    public async Task SearchAsync_IncludesPrimarySchools_WhenFeatureEnabledAndStatusExistsOnEstablishment()
    {
        _featureFlagServiceMock
            .Setup(x => x.IsEnabledAsync(Flags.EnablePrimarySchools))
            .ReturnsAsync(true);
        _indexReaderMock
            .Setup(x => x.SearchAsync("school", It.IsAny<int>()))
            .ReturnsAsync([(1, "Primary School")]);
        _establishmentRepositoryMock
            .Setup(x => x.GetEstablishmentsAsync(It.IsAny<IEnumerable<string>>()))
            .ReturnsAsync([
                new Establishment
                {
                    URN = "1",
                    EstablishmentName = "Primary School",
                    PhaseOfEducationId = "2",
                    PhaseOfEducationName = "Primary",
                    EstablishmentStatusId = "1"
                }
            ]);
        var results = await _sut.SearchAsync("school");

        results.Should().ContainSingle();
        results[0].URN.Should().Be("1");
    }


    //new
    [Fact]
    public async Task SuggestAsync_UsesSuggestionMaxResultsAndCapsResultsAtSuggestionReturnLimit()
    {
        var searchResults = Enumerable.Range(1, 11)
            .Select(urn => (urn: urn, resultText: $"School {urn:D2}"))
            .ToArray();

        _indexReaderMock
            .Setup(x => x.SearchAsync("school", It.IsAny<int>()))
            .ReturnsAsync(searchResults);
        _establishmentRepositoryMock
            .Setup(x => x.GetEstablishmentsAsync(It.IsAny<IEnumerable<string>>()))
            .ReturnsAsync(searchResults.Select(x => new Establishment
            {
                URN = x.urn.ToString(),
                EstablishmentName = x.resultText,
                PhaseOfEducationName = "Secondary",
                EstablishmentStatusId = "1"
            }).ToArray());

        var results = await _sut.SuggestAsync("school");

        results.Should().HaveCount(10);
        _indexReaderMock.Verify(x => x.SearchAsync("school", 100), Times.Once);
    }

    [Fact]
    public async Task SuggestAsync_FiltersOutPrimarySchools_WhenFeatureDisabled()
    {
        _indexReaderMock
            .Setup(x => x.SearchAsync("school", It.IsAny<int>()))
            .ReturnsAsync([(1, "Primary School"), (2, "Secondary School")]);
        _establishmentRepositoryMock
            .Setup(x => x.GetEstablishmentsAsync(It.IsAny<IEnumerable<string>>()))
            .ReturnsAsync([
                new Establishment { URN = "1", EstablishmentName = "Primary School", PhaseOfEducationName = "Primary", EstablishmentStatusId = "1" },
                new Establishment { URN = "2", EstablishmentName = "Secondary School", PhaseOfEducationName = "Secondary", EstablishmentStatusId = "1" }
            ]);

        var results = await _sut.SuggestAsync("school");

        results.Should().ContainSingle();
        results[0].URN.Should().Be("2");
    }

    [Fact]
    public async Task SuggestAsync_ExcludesSchools_WithProposedToOpenStatus()
    {
        _featureFlagServiceMock
            .Setup(x => x.IsEnabledAsync(Flags.EnablePrimarySchools))
            .ReturnsAsync(true);
        _indexReaderMock
            .Setup(x => x.SearchAsync("school", It.IsAny<int>()))
            .ReturnsAsync([(1, "Primary School")]);
        _establishmentRepositoryMock
            .Setup(x => x.GetEstablishmentsAsync(It.IsAny<IEnumerable<string>>()))
            .ReturnsAsync([
                new Establishment { URN = "1", EstablishmentName = "Primary School", PhaseOfEducationId = "2", PhaseOfEducationName = "Primary", EstablishmentStatusId = "4" }
            ]);

        var results = await _sut.SuggestAsync("school");

        results.Should().BeEmpty();
    }

    [Fact]
    public async Task SuggestAsync_IncludesClosedSchools_WithinEligibilityWindow()
    {
        var recentCloseDate = DateTime.UtcNow.AddYears(-1).ToString("dd-MM-yyyy");

        _featureFlagServiceMock
            .Setup(x => x.IsEnabledAsync(Flags.EnablePrimarySchools))
            .ReturnsAsync(true);
        _indexReaderMock
            .Setup(x => x.SearchAsync("school", It.IsAny<int>()))
            .ReturnsAsync([(1, "Primary School")]);
        _establishmentRepositoryMock
            .Setup(x => x.GetEstablishmentsAsync(It.IsAny<IEnumerable<string>>()))
            .ReturnsAsync([
                new Establishment
                {
                    URN = "1",
                    EstablishmentName = "Primary School",
                    PhaseOfEducationId = "2",
                    PhaseOfEducationName = "Primary",
                    EstablishmentStatusId = "2",
                    CloseDate = recentCloseDate
                }
            ]);

        var results = await _sut.SuggestAsync("school");

        results.Should().ContainSingle();
    }

    [Fact]
    public async Task SuggestAsync_ExcludesClosedSchools_BeyondEligibilityWindow()
    {
        var longAgoCloseDate = DateTime.UtcNow.AddYears(-5).ToString("dd-MM-yyyy");

        _featureFlagServiceMock
            .Setup(x => x.IsEnabledAsync(Flags.EnablePrimarySchools))
            .ReturnsAsync(true);
        _indexReaderMock
            .Setup(x => x.SearchAsync("school", It.IsAny<int>()))
            .ReturnsAsync([(1, "Primary School")]);
        _establishmentRepositoryMock
            .Setup(x => x.GetEstablishmentsAsync(It.IsAny<IEnumerable<string>>()))
            .ReturnsAsync([
                new Establishment
                {
                    URN = "1",
                    EstablishmentName = "Primary School",
                    PhaseOfEducationId = "2",
                    PhaseOfEducationName = "Primary",
                    EstablishmentStatusId = "2",
                    CloseDate = longAgoCloseDate
                }
            ]);

        var results = await _sut.SuggestAsync("school");

        results.Should().BeEmpty();
    }

    [Fact]
    public async Task SearchAsync_IncludesSecondarySchools_WhenStatusRecordMissing()
    {
        _indexReaderMock
            .Setup(x => x.SearchAsync("school", It.IsAny<int>()))
            .ReturnsAsync([(2, "Secondary School")]);
        _establishmentRepositoryMock
            .Setup(x => x.GetEstablishmentsAsync(It.IsAny<IEnumerable<string>>()))
            .ReturnsAsync([
                new Establishment { URN = "2", EstablishmentName = "Secondary School", PhaseOfEducationId = "4", PhaseOfEducationName = "Secondary" }
            ]);

        var results = await _sut.SearchAsync("school");

        results.Should().ContainSingle();
        results[0].URN.Should().Be("2");
    }

    [Theory]
    [InlineData("1")]
    [InlineData("3")]
    public async Task SearchAsync_IncludesSchools_WithIncludedStatusIds(string statusId)
    {
        _featureFlagServiceMock
            .Setup(x => x.IsEnabledAsync(Flags.EnablePrimarySchools))
            .ReturnsAsync(true);
        _indexReaderMock
            .Setup(x => x.SearchAsync("school", It.IsAny<int>()))
            .ReturnsAsync([(1, "Primary School")]);
        _establishmentRepositoryMock
            .Setup(x => x.GetEstablishmentsAsync(It.IsAny<IEnumerable<string>>()))
            .ReturnsAsync([
                new Establishment { URN = "1", EstablishmentName = "Primary School", PhaseOfEducationName = "Primary", PhaseOfEducationId = "2", EstablishmentStatusId = statusId }
            ]);

        var results = await _sut.SearchAsync("school");

        results.Should().ContainSingle();
    }

    [Fact]
    public async Task SearchAsync_ExcludesSchools_WithProposedToOpenStatusId()
    {
        _featureFlagServiceMock
            .Setup(x => x.IsEnabledAsync(Flags.EnablePrimarySchools))
            .ReturnsAsync(true);
        _indexReaderMock
            .Setup(x => x.SearchAsync("school", It.IsAny<int>()))
            .ReturnsAsync([(1, "Primary School")]);
        _establishmentRepositoryMock
            .Setup(x => x.GetEstablishmentsAsync(It.IsAny<IEnumerable<string>>()))
            .ReturnsAsync([
                new Establishment { URN = "1", EstablishmentName = "Primary School", PhaseOfEducationName = "Primary", PhaseOfEducationId = "2", EstablishmentStatusId = "4" }
            ]);

        var results = await _sut.SearchAsync("school");

        results.Should().BeEmpty();
    }

    [Fact]
    public async Task SearchAsync_ExcludesSecondarySchools_WithProposedToOpenStatusId_WhenPrimaryFeatureEnabled()
    {
        _featureFlagServiceMock
            .Setup(x => x.IsEnabledAsync(Flags.EnablePrimarySchools))
            .ReturnsAsync(true);
        _indexReaderMock
            .Setup(x => x.SearchAsync("school", It.IsAny<int>()))
            .ReturnsAsync([(1, "Secondary School")]);
        _establishmentRepositoryMock
            .Setup(x => x.GetEstablishmentsAsync(It.IsAny<IEnumerable<string>>()))
            .ReturnsAsync([
                new Establishment
                {
                    URN = "1",
                    EstablishmentName = "Secondary School",
                    PhaseOfEducationName = "Secondary",
                    EstablishmentStatusId = "4"
                }
            ]);

        var results = await _sut.SearchAsync("school");

        results.Should().BeEmpty();
    }

    [Fact]
    public async Task SearchAsync_IncludesSecondarySchools_ClosedWithinEligibilityWindow()
    {
        var recentCloseDate = DateTime.UtcNow.AddYears(-1).ToString("dd-MM-yyyy");

        _indexReaderMock
            .Setup(x => x.SearchAsync("school", It.IsAny<int>()))
            .ReturnsAsync([(1, "Secondary School")]);
        _establishmentRepositoryMock
            .Setup(x => x.GetEstablishmentsAsync(It.IsAny<IEnumerable<string>>()))
            .ReturnsAsync([
                new Establishment
                {
                    URN = "1",
                    EstablishmentName = "Secondary School",
                    PhaseOfEducationName = "Secondary",
                    EstablishmentStatusId = "2",
                    CloseDate = recentCloseDate
                }
            ]);

        var results = await _sut.SearchAsync("school");

        results.Should().ContainSingle();
    }

    [Fact]
    public async Task SearchAsync_ExcludesSecondarySchools_ClosedBeyondEligibilityWindow()
    {
        var longAgoCloseDate = DateTime.UtcNow.AddYears(-5).ToString("dd-MM-yyyy");

        _indexReaderMock
            .Setup(x => x.SearchAsync("school", It.IsAny<int>()))
            .ReturnsAsync([(1, "Secondary School")]);
        _establishmentRepositoryMock
            .Setup(x => x.GetEstablishmentsAsync(It.IsAny<IEnumerable<string>>()))
            .ReturnsAsync([
                new Establishment
                {
                    URN = "1",
                    EstablishmentName = "Secondary School",
                    PhaseOfEducationName = "Secondary",
                    EstablishmentStatusId = "2",
                    CloseDate = longAgoCloseDate
                }
            ]);

        var results = await _sut.SearchAsync("school");

        results.Should().BeEmpty();
    }

    [Theory]
    [InlineData("0", "Not applicable")]
    [InlineData("1", "Nursery")]
    [InlineData("3", "Middle deemed primary")]
    [InlineData("5", "Middle deemed secondary")]
    [InlineData("6", "16 plus")]
    public async Task SearchAsync_ExcludesSchools_WithUnsupportedPhaseIds(string phaseId, string phaseName)
    {
        _featureFlagServiceMock
            .Setup(x => x.IsEnabledAsync(Flags.EnablePrimarySchools))
            .ReturnsAsync(true);
        _indexReaderMock
            .Setup(x => x.SearchAsync("school", It.IsAny<int>()))
            .ReturnsAsync([(1, "Excluded School")]);
        _establishmentRepositoryMock
            .Setup(x => x.GetEstablishmentsAsync(It.IsAny<IEnumerable<string>>()))
            .ReturnsAsync([
                new Establishment { URN = "1", EstablishmentName = "Excluded School", PhaseOfEducationName = phaseName, PhaseOfEducationId = phaseId, EstablishmentStatusId = "1" }
            ]);

        var results = await _sut.SearchAsync("school");

        results.Should().BeEmpty();
    }
}
