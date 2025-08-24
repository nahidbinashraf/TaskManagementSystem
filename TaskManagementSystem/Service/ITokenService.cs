using TaskManagementSystem.Models.DTOs;
using TaskManagementSystem.Models.Entities;

namespace TaskManagementSystem.Service
{
    public interface ITokenService
    {
        string CreateToken(LoginDto user);
    }
}
