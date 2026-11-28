using E_Commerce.Application.Common;
using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Identity;
using E_Commerce.Infrastructure.Identity.Entities;
using Microsoft.AspNetCore.Identity;

namespace E_Commerce.Infrastructure.Identity.Services;

public class IdentityService : IIdentityService
{
    private readonly UserManager<ApplicationUser> userManager;

    public IdentityService(UserManager<ApplicationUser> userManager)
    {
        this.userManager = userManager;
    }

    public async Task<Result<bool>> CheckPasswordAsync(string email, string password)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user == null)
            return Result<bool>.Fail(Error.NotFound("User is not found", $"User with email {email} is not found"));
        else
            return await userManager.CheckPasswordAsync(user, password);
    }

    public async Task<Result<IdentityUserResult>> CreateUserAsync(RegisterDto registerDto)
    {
        var user = new ApplicationUser()
        {
            Email = registerDto.Email,
            PhoneNumber = registerDto.PhoneNumber,
            UserName = registerDto.UserName,
            DisplayName = registerDto.DisplayName
        };
        var result = await userManager.CreateAsync(user, registerDto.Password);
        if (!result.Succeeded)
        {
            var errors = result.Errors.Select(e => new Error(e.Code, e.Description, ErrorType.Conflict)).ToList();
            return Result<IdentityUserResult>.Fail(errors);
        }

        return Result<IdentityUserResult>.Ok(new IdentityUserResult(user.Id, user.DisplayName, user.Email, user.UserName));

    }

    public async Task<Result<IdentityUserResult>> FindUserByEmail(string email)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user == null)
            return Result<IdentityUserResult>.Fail(Error.NotFound("User is not found", $"User with email {email} is not found"));
        else
            return Result<IdentityUserResult>.Ok(new IdentityUserResult(user.Id, user.DisplayName, user.Email, user.UserName));

    }
}
