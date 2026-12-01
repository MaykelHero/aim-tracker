using AimTracker.Models;
using OrchardCore.ContentManagement;
using YesSql.Indexes;

namespace AimTracker.Indexes;

/// <summary>
/// SQL index table with one row per published session. Weekly totals and streaks are calculated
/// from this table, so no content items need to be loaded and deserialized.
/// </summary>
public class AimSessionPartIndex : MapIndex
{
    public string ContentItemId { get; set; } = string.Empty;

    public DateTime PlayedOn { get; set; }

    public string Technique { get; set; } = string.Empty;

    public string Exercise { get; set; } = string.Empty;

    public int Minutes { get; set; }

    public double? VoltaicScore { get; set; }
}

public class AimSessionPartIndexProvider : IndexProvider<ContentItem>
{
    public override void Describe(DescribeContext<ContentItem> context)
    {
        context.For<AimSessionPartIndex>()
            .Map(contentItem =>
            {
                var part = contentItem.As<AimSessionPart>();

                // Only published content items that really carry the part are indexed.
                if (part == null || !contentItem.Published || part.PlayedOn == null)
                {
                    return null;
                }

                return new AimSessionPartIndex
                {
                    ContentItemId = contentItem.ContentItemId,
                    PlayedOn = part.PlayedOn.Value.Date,
                    Technique = part.Technique.ToString(),
                    Exercise = part.Exercise,
                    Minutes = part.Minutes,
                    VoltaicScore = part.VoltaicScore,
                };
            });
    }
}
