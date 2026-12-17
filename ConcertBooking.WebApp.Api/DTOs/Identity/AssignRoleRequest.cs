namespace ConcertBooking.WebApp.Api.DTOs.Identity;

public class AssignRoleRequest
{
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
}
