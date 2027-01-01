using System.ComponentModel.DataAnnotations;
namespace Relaydesk.Models;
public class RequestComment
{
    public int Id { get; set; }
    public int ServiceRequestId { get; set; }
    public ServiceRequest? ServiceRequest { get; set; }
    [Required, StringLength(2000)] public string Message { get; set; } = "";
    [Required] public string AuthorId { get; set; } = "";
    public ApplicationUser? Author { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}