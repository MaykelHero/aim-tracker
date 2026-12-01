using Microsoft.Extensions.Options;
using OrchardCore.ResourceManagement;

namespace DarkAimTheme;

/// <summary>Registers the theme's stylesheet and script so the layout can request them by name.</summary>
public class ResourceManagementOptionsConfiguration : IConfigureOptions<ResourceManagementOptions>
{
    private static readonly ResourceManifest _manifest = BuildManifest();

    public void Configure(ResourceManagementOptions options) => options.ResourceManifests.Add(_manifest);

    private static ResourceManifest BuildManifest()
    {
        var manifest = new ResourceManifest();

        manifest
            .DefineStyle("DarkAimTheme")
            .SetUrl("~/DarkAimTheme/css/dark.css")
            .SetVersion("1.0.0");

        manifest
            .DefineScript("DarkAimThemeScript")
            .SetUrl("~/DarkAimTheme/js/theme.js")
            .SetVersion("1.0.0");

        return manifest;
    }
}
