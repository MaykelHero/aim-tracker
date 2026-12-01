using OrchardCore.Modules.Manifest;

// Module manifest: how Orchard Core discovers the module and lists it under Tools > Features.
[assembly: Module(
    Name = "Aim Tracker",
    Author = "Taha",
    Website = "",
    Version = "1.0.0",
    Description = "A Duolingo style practice tracker for Aimlabs: streaks, weekly checklist and recap.",
    Category = "Content Management",
    Dependencies = new[] { "OrchardCore.Contents", "OrchardCore.ContentTypes", "OrchardCore.Settings", "OrchardCore.Recipes", "OrchardCore.Users", "OrchardCore.Widgets" }
)]
