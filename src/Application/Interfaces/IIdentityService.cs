using System.Threading.Tasks;
using Application.DTOs;

namespace Application.Interfaces;

public interface IIdentityService
{
    Task<TokenDto?> LoginAsync(LoginDto loginDto);
    Task<TokenDto?> RefreshTokenAsync(RefreshRequestDto refreshRequestDto);
    Task<bool> RegisterAsync(LoginDto registerDto); // Simple registration helper
}
