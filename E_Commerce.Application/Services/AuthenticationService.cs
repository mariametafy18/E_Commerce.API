using E_Commerce.Application.Common;
using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Identity;

namespace E_Commerce.Application.Services;

public class AuthenticationService : IAuthenticationService
{
    private readonly IIdentityService identityService;

    public AuthenticationService(IIdentityService identityService)
    {
        this.identityService = identityService;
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

        return new UserDto()
        {
            Email = loginDto.Email,
            DisplayName = userResult.data.DisplayName,
            Token = "Token"
        };
    }

    public async Task<Result<UserDto>> RegisterAsync(RegisterDto registerDto)
    {
        var userResult = await identityService.CreateUserAsync(registerDto);

        if (!userResult.IsSuccess)
            return Result<UserDto>.Fail(userResult.Errors);

        return Result<UserDto>.Ok(new UserDto()
        {
            DisplayName = userResult.data.DisplayName,
            Email = userResult.data.Email,
            Token = "Token"
        });
    }
}
