using E_Commerce.Application.Common;
using E_Commerce.Application.DTOs.Identity;

namespace E_Commerce.Application.Contracts;

public interface IIdentityService
{
    Task<Result<IdentityUserResult>> FindUserByEmail(string email);
    Task<Result<bool>> CheckPasswordAsync(string eamil, string password);
    Task<Result<IdentityUserResult>> CreateUserAsync(RegisterDto registerDto);

}
