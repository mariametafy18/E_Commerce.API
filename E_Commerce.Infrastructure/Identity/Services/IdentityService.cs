using E_Commerce.Application.Common;
using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Identity;
using E_Commerce.Infrastructure.Identity.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics.Metrics;
using System.IO;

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

    public async Task<Result<bool>> EmailExistAsync(string email)
    {
        return await userManager.FindByEmailAsync(email) is not null;
    }

    public async Task<Result<IdentityUserResult>> FindUserByEmail(string email)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user == null)
            return Result<IdentityUserResult>.Fail(Error.NotFound("User is not found", $"User with email {email} is not found"));
        else
            return Result<IdentityUserResult>.Ok(new IdentityUserResult(user.Id, user.DisplayName, user.Email, user.UserName));

    }

    public async Task<Result<AddressDto>> GetUserAddressByemailAsync(string email)
    {
        var user = await userManager.Users.Include(x => x.Address).FirstOrDefaultAsync(x => x.Email == email);

        if (user?.Address == null)
            return Result<AddressDto>.Fail(Error.NotFound("User is not found", $"User whith email {email} is not found"));
       
        var address = user.Address;

        return new AddressDto()
        {
            City = address.City,
            Country = address.Country,
            FirstName = address.FirstName,
            LastName = address.LastName,
            Street = address.Street,
        };
    }

    public async Task<Result<IReadOnlyList<string>>> GetUserRoles(string email)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user == null)
            return Result< IReadOnlyList<string>>.Fail(Error.NotFound("User is not found", $"User with email {email} is not found"));
      
        var roles = await userManager.GetRolesAsync(user);
        
        return roles.ToList();
    }

    public async Task<Result<AddressDto>> UpdateOrInsertUserAddressAsync(string email, AddressDto address)
    {
        var user = await userManager.Users.Include(x => x.Address).FirstOrDefaultAsync(x => x.Email == email);
        if (user?.Address == null)
        {
            user.Address = new Address()
            {
                City = address.City,
                Country = address.Country,
                FirstName = address.FirstName,
                LastName = address.LastName,
                Street = address.Street,
            };
        }
        else
        {
            user.Address.City = address.City;
            user.Address.Country = address.Country;
            user.Address.FirstName = address.FirstName;
            user.Address.LastName = address.LastName;
            user.Address.Street = address.Street;
        }

        var result = await userManager.UpdateAsync(user);

        if (result.Succeeded)
            return address;
        else
            return Result<AddressDto>.Fail(Error.Failure("UpdateOrInsertAddress.Failure", string.Join(',', result.Errors.Select(e => e.Description))));
    }
}
