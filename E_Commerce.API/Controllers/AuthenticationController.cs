
using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Identity;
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

}
