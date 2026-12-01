using AimTracker.Models;
using AimTracker.Services;
using OrchardCore.ContentManagement.Handlers;

namespace AimTracker.Handlers;

/// <summary>Reacts to the content item lifecycle of items that carry an AimSessionPart.</summary>
public class AimSessionPartHandler : ContentPartHandler<AimSessionPart>
{
    private readonly AimCacheVersion _cacheVersion;

    public AimSessionPartHandler(AimCacheVersion cacheVersion)
    {
        _cacheVersion = cacheVersion;
    }

    public override Task UpdatedAsync(UpdateContentContext context, AimSessionPart part)
    {
        // The list view and search show the display text, so keep it readable.
        context.ContentItem.DisplayText = AimSessionPart.BuildDisplayText(part.Exercise, part.Minutes, part.PlayedOn);
        return Task.CompletedTask;
    }

    public override Task PublishedAsync(PublishContentContext context, AimSessionPart part)
    {
        _cacheVersion.Bump();
        return Task.CompletedTask;
    }

    public override Task UnpublishedAsync(PublishContentContext context, AimSessionPart part)
    {
        _cacheVersion.Bump();
        return Task.CompletedTask;
    }

    public override Task RemovedAsync(RemoveContentContext context, AimSessionPart part)
    {
        _cacheVersion.Bump();
        return Task.CompletedTask;
    }
}
