namespace TaskManagementSystem.Models.DTOs
{
    public record LoginDto(int Id, string FullName, string Email, UserRole Role, string PasswordHash);

    public record LoginRequest(string Email, string Password);

}
