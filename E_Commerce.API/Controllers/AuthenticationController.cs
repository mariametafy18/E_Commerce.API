
using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers;


public class AuthenticationController : ApiBaseController
{
    private readonly IAuthenticationService authenticationService;

    public AuthenticationController(IAuthenticationService authenticationService)
    {
        this.authenticationService = authenticationService;
    }
    [HttpPost("login")]
    public async Task<ActionResult<UserDto>> Login(LoginDto loginDto)
    {
        return ToActionResult(await authenticationService.LoginAsync(loginDto));
    }

    [HttpPost("register")]
    public async Task<ActionResult<UserDto>> Register(RegisterDto registerDto)
    {
        return ToActionResult(await authenticationService.RegisterAsync(registerDto));
    }
    [HttpGet("emailExists")]
    public async Task<ActionResult<bool>> CheckEmail([FromQuery] string email)
    {
        return ToActionResult(await authenticationService.CheckEmailExistAsync(email));
    }
    [Authorize]
    [HttpGet("currentUser")]
    public async Task<ActionResult<UserDto>> GetCurrentUser()
    {
        return ToActionResult(await authenticationService.GetCurrentUserAsync(GetEmailFromToken()));
    }
    [Authorize]
    [HttpGet("address")]
    public async Task<ActionResult<AddressDto>> GetCurrentUserAddress()
    {
        return ToActionResult(await authenticationService.GetUserAddressAsync(GetEmailFromToken()));
    }
    [Authorize]
    [HttpPut("address")]
    public async Task<ActionResult<AddressDto>> UpdateUserAddress(AddressDto address)
    {
        return ToActionResult(await authenticationService.UpSertUserAddressAsync(GetEmailFromToken(), address));
    }
}
