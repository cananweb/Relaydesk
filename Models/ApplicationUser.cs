using Microsoft.AspNetCore.Identity;
namespace Relaudesk.Models;
public class ApplicationUser : IdentityUser { public string? DisplayName { get; set; } }