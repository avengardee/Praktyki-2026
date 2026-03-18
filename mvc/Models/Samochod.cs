using Microsoft.AspNetCore.Identity;
namespace mvc.Models;

public class Samochod
{
    public int Id { get; set; }
    public string Marka { get; set; } = "";
    public string Model { get; set; } = "";
    public int Rok { get; set; }
    public string? UserId { get; set; }
    public ApplicationUser? User { get; set; }
}