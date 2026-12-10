using System.ComponentModel.DataAnnotations;

public class clsUser
{
    [Key]
    public int UserId { get; set; }

    public string Name { get; set; } = null!;
    public string Password { get; set; } = null!;
    public string Email { get; set; } = null!;
}