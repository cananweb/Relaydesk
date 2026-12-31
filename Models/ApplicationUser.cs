using Microsoft.AspNetCore.Identity;
namespace Relaydesk.Models;
public class ApplicationUser : IdentityUser { public string? DisplayName { get; set; } }