using Ecommerce.Application.Common;
using Ecommerce.Application.DTOs;
using Ecommerce.Application.Interfaces;
using Ecommerce.Domain.Entities;
using Ecommerce.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Ecommerce.Infrastructure.Identity;

public class AuthService : IAuthService
{
    private readonly UserManager<AppUser> _users;
    private readonly AppDbContext _context;
    private readonly JwtSettings _jwt;

    public AuthService(
        UserManager<AppUser> users,
        AppDbContext context,
        JwtSettings jwt)
    {
        _users = users;
        _context = context;
        _jwt = jwt;
    }

    public async Task<AuthResultDto> RegisterAsync(RegisterDto dto)
    {
        var user = new AppUser
        {
            UserName = dto.Email,
            Email = dto.Email
        };

        var result = await _users.CreateAsync(user, dto.Password);

        if (!result.Succeeded)
        {
            return new AuthResultDto(
                false,
                null,
                result.Errors.Select(e => e.Description));
        }

        _context.Customers.Add(new Customer
        {
            FullName = dto.FullName,
            Email = dto.Email,
            UserId = user.Id
        });

        await _context.SaveChangesAsync();

        return await LoginAsync(
            new LoginDto(dto.Email, dto.Password));
    }

    public async Task<AuthResultDto> LoginAsync(LoginDto dto)
    {
        var user = await _users.FindByEmailAsync(dto.Email);

        if (user is null ||
            !await _users.CheckPasswordAsync(user, dto.Password))
        {
            return new AuthResultDto(
                false,
                null,
                new[] { "Wrong email or password" });
        }

        var roles = await _users.GetRolesAsync(user);

        var token = CreateToken(user, roles);

        return new AuthResultDto(
            true,
            token,
            Array.Empty<string>());
    }

    private string CreateToken(AppUser user, IList<string> roles)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Email, user.Email!)
        };

        claims.AddRange(
            roles.Select(r => new Claim(ClaimTypes.Role, r)));

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_jwt.Key));

        var token = new JwtSecurityToken(
            issuer: _jwt.Issuer,
            audience: _jwt.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_jwt.ExpiryMinutes),
            signingCredentials: new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256));

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}