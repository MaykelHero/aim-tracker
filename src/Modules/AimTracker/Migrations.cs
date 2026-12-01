using AimTracker.Indexes;
using AimTracker.Models;
using OrchardCore.ContentManagement.Metadata;
using OrchardCore.ContentManagement.Metadata.Settings;
using OrchardCore.Data.Migration;
using YesSql.Sql;

namespace AimTracker;

/// <summary>Creates the content definitions and the SQL index table when the feature is enabled.</summary>
public sealed class Migrations : DataMigration
{
    private readonly IContentDefinitionManager _contentDefinitionManager;

    public Migrations(IContentDefinitionManager contentDefinitionManager)
    {
        _contentDefinitionManager = contentDefinitionManager;
    }

    public async Task<int> CreateAsync()
    {
        await _contentDefinitionManager.AlterPartDefinitionAsync(nameof(AimSessionPart), part => part
            .WithDescription("Exercise, minutes and optional stats of one practice entry."));

        await _contentDefinitionManager.AlterPartDefinitionAsync(nameof(AimTodayPart), part => part
            .WithDescription("Shows today's minutes, goal and streak."));

        await _contentDefinitionManager.AlterPartDefinitionAsync(nameof(AimWeekPart), part => part
            .WithDescription("Shows the weekly checklist."));

        await _contentDefinitionManager.AlterTypeDefinitionAsync("TrainingSession", type => type
            .DisplayedAs("Training Session")
            .Creatable()
            .Listable()
            .WithPart(nameof(AimSessionPart)));

        await _contentDefinitionManager.AlterTypeDefinitionAsync("AimTodayWidget", type => type
            .DisplayedAs("Aim Today Widget")
            .Stereotype("Widget")
            .WithPart(nameof(AimTodayPart)));

        await _contentDefinitionManager.AlterTypeDefinitionAsync("AimWeekWidget", type => type
            .DisplayedAs("Aim Week Widget")
            .Stereotype("Widget")
            .WithPart(nameof(AimWeekPart)));

        await SchemaBuilder.CreateMapIndexTableAsync<AimSessionPartIndex>(table => table
            .Column<string>("ContentItemId", column => column.WithLength(26))
            .Column<DateTime>("PlayedOn")
            .Column<string>("Technique", column => column.WithLength(16))
            .Column<string>("Exercise", column => column.WithLength(64))
            .Column<int>("Minutes")
            .Column<double>("VoltaicScore", column => column.Nullable()));

        await SchemaBuilder.AlterIndexTableAsync<AimSessionPartIndex>(table => table
            .CreateIndex("IDX_AimSessionPartIndex_DocumentId_PlayedOn", "DocumentId", "PlayedOn", "Technique"));

        return 1;
    }
}
