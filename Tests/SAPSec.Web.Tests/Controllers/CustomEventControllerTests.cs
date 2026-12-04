using Dfe.Analytics.Events;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Moq;
using NSubstitute;
using SAPSec.Core.CustomEvents;
using SAPSec.Web.Configuration;
using SAPSec.Web.Controllers;
using System.Net;

namespace SAPSec.Web.Tests.Controllers;

public class CustomEventControllerTests
{
    private readonly Mock<ICustomEventService> _customEventServiceMock;
    private readonly Mock<IOptions<CustomEventLocations>> _optionsMock;
    private readonly CustomEventController _sut;

    public CustomEventControllerTests()
    {
        _customEventServiceMock = new Mock<ICustomEventService>();
        _optionsMock = new Mock<IOptions<CustomEventLocations>>();
        _optionsMock.Setup(x => x.Value).Returns(new CustomEventLocations
        {
            FeedbackForm = "https://forms.cloud.microsoft",
            SignIn = "/auth/signin",
            MailTo = "mailto:",
            ServiceUrls = [
                "https://compare-connect-similar-schools.education.gov.uk",
                "https://compare-connect-similar-schools-test.test.teacherservices.cloud",
                "https://test.compare-connect-similar-schools.gov.uk"]
        });
        _sut = new CustomEventController(_customEventServiceMock.Object, _optionsMock.Object);
    }

    [Theory]
    [InlineData("https://forms.cloud.microsoft/Pages", "feedback_link_click")]
    [InlineData("https://compare-connect-similar-schools.education.gov.uk/auth/signin", "cta_start_now_click")]
    [InlineData("https://www.example.com", "outbound_link_click")]
    [InlineData("mailto:test@example.com", "mailto_link_click")]
    public async Task CustomEventTracking_SendsCustomEvent(string url, string eventName)
    {
        var clickData = new EventData { EventType = EventType.LinkClick, LinkText = "text", LinkUrl = url };

        var result = await _sut.CustomEventTracking(clickData);

        result.Should().BeOfType<OkResult>();

        _customEventServiceMock.Verify(x => x.SendCustomEvent(It.Is<EventData>(c => c.LinkUrl == url), eventName), Times.Once);
    }

    [Fact]
    public async Task CustomEventTracking_PreservesLinkTextAndUrl()
    {
        var eventData = new EventData { EventType = EventType.LinkClick, LinkText = "Start now", LinkUrl = "https://compare-connect-similar-schools.education.gov.uk/auth/signin" };

        await _sut.CustomEventTracking(eventData);

        _customEventServiceMock.Verify(x => x.SendCustomEvent(
            It.Is<EventData>(c => c.LinkText == "Start now" && c.LinkUrl == eventData.LinkUrl), "cta_start_now_click"), Times.Once);
    }

    [Theory]
    [InlineData("open")]
    [InlineData("close")]
    public async Task CustomEventTracking_SendsDetailsClick(string interaction)
    {
        var eventData = new EventData
        {
            EventType = EventType.DetailsClick,
            DetailsSectionName = "Progress 8",
            DetailsSectionLabel = "Information about Progress 8",
            DetailsInteractionType = interaction
        };

        var result = await _sut.CustomEventTracking(eventData);

        result.Should().BeOfType<OkResult>();
        _customEventServiceMock.Verify(x => x.SendCustomEvent(eventData, "details_click"), Times.Once);
    }

    [Fact]
    public async Task CustomEventTracking_UnknownEventType_ReturnsBadRequest()
    {
        var result = await _sut.CustomEventTracking(new EventData { EventType = "other" });

        result.Should().BeOfType<BadRequestObjectResult>();
        _customEventServiceMock.Verify(x => x.SendCustomEvent(It.IsAny<EventData>(), It.IsAny<string>()), Times.Never);
    }

    [Theory]
    [InlineData("https://compare-connect-similar-schools.education.gov.uk/school/123456")]
    [InlineData("https://compare-connect-similar-schools-test.test.teacherservices.cloud/school/123456")]
    [InlineData("https://test.compare-connect-similar-schools.gov.uk/school/123456")]
    [InlineData("https://compare-connect-similar-schools-pr-240.test.teacherservices.cloud/school/123456")]
    public async Task PostCustomEventTracking_DoesNotSendEventForNonMatchingUrls(string url)
    {
        var clickData = new EventData { EventType = EventType.LinkClick, LinkText = "text", LinkUrl = url };

        var result = await _sut.CustomEventTracking(clickData);

        result.Should().BeOfType<OkResult>();

        _customEventServiceMock.Verify(x => x.SendCustomEvent(It.Is<EventData>(c => c.LinkUrl == url), It.IsAny<string>()), Times.Never);
    }
}