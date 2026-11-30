using Dfe.Analytics.AspNetCore;
using Dfe.Analytics.Events;
using SAPSec.Core.CustomEvents;

namespace SAPSec.Web.Services;

/// <summary>
/// Creates and sends custom events to Big Query using Dfe.Analytics.
/// </summary>
/// <param name="httpContextAccessor"></param>
/// <param name="eventSender"></param>
public class CustomEventService(IHttpContextAccessor httpContextAccessor, IEventSender eventSender) : ICustomEventService
{
    public async Task SendCustomEvent(EventData eventData, string eventName)
    {
        var customEvent = eventSender.CreateEvent(eventName);

        switch (eventData.EventType)
        {
            case EventType.LinkClick:
                customEvent.AddData("link_text", eventData.LinkText ?? string.Empty);
                customEvent.AddData("link_url", eventData.LinkUrl ?? string.Empty);
                break;
            case EventType.DetailsClick:
                customEvent.AddData("section_name", eventData.DetailsSectionName ?? string.Empty);
                customEvent.AddData("details_label", eventData.DetailsSectionLabel ?? string.Empty);
                customEvent.AddData("interaction_type", eventData.DetailsInteractionType ?? string.Empty);
                break;
            default:
                throw new ArgumentException($"Unknown event type: {eventData.EventType}");
        }

        SetPageLocation(customEvent);

        await eventSender.SendEventAsync(customEvent);

        // Ignore the web request event for this custom event to avoid creating a duplicate entry in Big Query
        httpContextAccessor?.HttpContext?.IgnoreWebRequestEvent();
    }

    private void SetPageLocation(Event customEvent)
    {
        var request = httpContextAccessor?.HttpContext?.Request;
        if (request is null) return;

        var referer = request.Headers.Referer.ToString();
        if (!string.IsNullOrEmpty(referer))
        {
            customEvent.RequestReferer = referer;
            if (Uri.TryCreate(referer, UriKind.Absolute, out var uri))
            {
                customEvent.RequestPath = uri.AbsolutePath;
            }
        }

        var userAgent = request.Headers.UserAgent.ToString();
        if (!string.IsNullOrEmpty(userAgent))
        {
            customEvent.RequestUserAgent = userAgent;
        }
    }

    public async Task IgnoreWebRequestEvent()
    {
        httpContextAccessor?.HttpContext?.IgnoreWebRequestEvent();
    }
}
