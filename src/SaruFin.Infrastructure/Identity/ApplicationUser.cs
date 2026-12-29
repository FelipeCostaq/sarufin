using Microsoft.AspNetCore.Identity;

namespace SaruFin.Infrastructure.Identity;

public class ApplicationUser : IdentityUser<Guid>
{
    public string Name { get; set; } = string.Empty;
    public Guid AvatarSeed = Guid.CreateVersion7();
    public string AvatarUrl => $"https://api.dicebear.com/11.x/big-smile/svg?seed={AvatarSeed}";
}   