using OrchardCore.Security.Permissions;

namespace AimTracker;

public class AimPermissions : IPermissionProvider
{
    public static readonly Permission ManageAimTraining =
        new("ManageAimTraining", "Log and review aim training sessions");

    public Task<IEnumerable<Permission>> GetPermissionsAsync() =>
        Task.FromResult<IEnumerable<Permission>>(new[] { ManageAimTraining });

    public IEnumerable<PermissionStereotype> GetDefaultStereotypes() => new[]
    {
        new PermissionStereotype
        {
            Name = "Administrator",
            Permissions = new[] { ManageAimTraining },
        },
    };
}
