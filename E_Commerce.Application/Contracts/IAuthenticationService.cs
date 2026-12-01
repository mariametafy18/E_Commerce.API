using E_Commerce.Application.Common;
using E_Commerce.Application.DTOs.Identity;

namespace E_Commerce.Application.Contracts;
public interface IAuthenticationService
{
    Task<Result<UserDto>> LoginAsync(LoginDto loginDto);
    Task<Result<UserDto>> RegisterAsync(RegisterDto registerDto);
    Task<Result<bool>> CheckEmailExistAsync(string email);
    Task<Result<UserDto>> GetCurrentUserAsync(string email);
    Task<Result<AddressDto>> GetUserAddressAsync(string email);
    Task<Result<AddressDto>> UpSertUserAddressAsync(string email, AddressDto address);
}
