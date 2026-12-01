using E_Commerce.Application.Common;
using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Identity;

namespace E_Commerce.Application.Services;

public class AuthenticationService : IAuthenticationService
{
    private readonly IIdentityService identityService;
    private readonly ITokenService tokenService;

    public AuthenticationService(IIdentityService identityService, ITokenService tokenService)
    {
        this.identityService = identityService;
        this.tokenService = tokenService;
    }

    public async Task<Result<bool>> CheckEmailExistAsync(string email)
    {
        return await identityService.EmailExistAsync(email);
    }

    public async Task<Result<UserDto>> GetCurrentUserAsync(string email)
    {
        var userResult = await identityService.FindUserByEmail(email);

        var user = userResult.data;
        var roles = await identityService.GetUserRoles(user.Email);
        var token = tokenService.CreateToken(user.Id, user.Email, user.UserName, roles.data);
        return new UserDto() { Email = email, DisplayName = user.DisplayName, Token = token };
    }

    public async Task<Result<AddressDto>> GetUserAddressAsync(string email)
    {
        return await identityService.GetUserAddressByemailAsync(email);
    }

    public async Task<Result<UserDto>> LoginAsync(LoginDto loginDto)
    {
        var userResult = await identityService.FindUserByEmail(loginDto.Email);
        if (!userResult.IsSuccess)
            return Result<UserDto>.Fail(userResult.Errors);

        var passwordResult = await identityService.CheckPasswordAsync(loginDto.Email, loginDto.Password);
        
        if (!passwordResult.IsSuccess)
            return Result<UserDto>.Fail(userResult.Errors);

        if (!passwordResult.data)
            return Result<UserDto>.Fail(Error.Unauthorized("Invalid Email or Password"));

        var user = userResult.data;
        var roles = await identityService.GetUserRoles(user.Email);
        var token = tokenService.CreateToken(user.Id, user.Email, user.UserName, roles.data);


        return new UserDto()
        {
            Email = loginDto.Email,
            DisplayName = userResult.data.DisplayName,
            Token = token
        };
    }

    public async Task<Result<UserDto>> RegisterAsync(RegisterDto registerDto)
    {
        var userResult = await identityService.CreateUserAsync(registerDto);

        if (!userResult.IsSuccess)
            return Result<UserDto>.Fail(userResult.Errors);

        var user = userResult.data;
        var roles = await identityService.GetUserRoles(user.Email);
        var token = tokenService.CreateToken(user.Id, user.Email, user.UserName, roles.data);

        return Result<UserDto>.Ok(new UserDto()
        {
            DisplayName = userResult.data.DisplayName,
            Email = userResult.data.Email,
            Token = token
        });
    }

    public async Task<Result<AddressDto>> UpSertUserAddressAsync(string email, AddressDto address)
    {
        return await identityService.UpdateOrInsertUserAddressAsync(email, address);
    }
}
