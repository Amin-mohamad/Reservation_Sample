using ReservationSystem.Core.DTOs;

namespace ReservationSystem.Core.Interfaces
{
    public interface IAuthService
    {
        Task Register(RegisterUserDto dto);
        Task<string> Login(LoginDto dto);
    }
}
