using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using SparePackaging.Application.AppSettings;
using SparePackaging.Application.Dtos;
using SparePackaging.Application.Helpers.Extensions;
using SparePackaging.Application.IServices;
using SparePackaging.Application.ViewModels;
using SparePackaging.Domain.Interfaces;
using SparePackaging.Domain.Models;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Reflection.Metadata.Ecma335;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;

namespace SparePackaging.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly JwtSettings _jwtSettings;
        private readonly IUnitOfWork _unitOfwork;
        private readonly IValidator<RegisterDto> _registerValidator;
        public AuthService(UserManager<ApplicationUser> userManager, IOptions<JwtSettings> jwtsettings, IUnitOfWork unitOfWork, RoleManager<IdentityRole> roleManager, IValidator<RegisterDto> registerValidator)
        {
            _userManager = userManager;
            _jwtSettings = jwtsettings.Value;
            _unitOfwork = unitOfWork;
            _roleManager = roleManager;
            _registerValidator = registerValidator;
        }


        public async Task<JwtTokenVM> Login(LoginDto LoginDto)
        {
            var jwtTokenVm = new JwtTokenVM();
            if (LoginDto == null)
            {
                jwtTokenVm.Error = "InValid Input";
                return jwtTokenVm;
            }
            if (string.IsNullOrEmpty(LoginDto.UserName))
            {
                jwtTokenVm.Error = "User Name is Required";
                return jwtTokenVm;
            }
            if (string.IsNullOrEmpty(LoginDto.Password))
            {
                jwtTokenVm.Error = "Password is Required";
                return jwtTokenVm;
            }
            var existingUser = await _userManager.FindByNameAsync(LoginDto.UserName);
            if (existingUser == null)
            {
                jwtTokenVm.Error = "User Not Found";
                return jwtTokenVm;
            }
            var lockedOut = await _userManager.IsLockedOutAsync(existingUser);

            if (lockedOut)
            {
                jwtTokenVm.Error = "Account locked out";
                return jwtTokenVm;
            }

            var passwordValid = await _userManager.CheckPasswordAsync(
                existingUser, LoginDto.Password);

            if (!passwordValid)
            {
                await _userManager.AccessFailedAsync(existingUser);

                jwtTokenVm.Error = "Username or password is invalid";
                return jwtTokenVm;
            }
            //Generate Claims Identity
            var claimsIdentity =await GnerateClaimsIdentity(existingUser);
            //Generate JWT Token
            var jwtToken = GenerateAccessToken(claimsIdentity);
            //Generate RefreshToke
            var RefreshToken = await GenerateRefreshToken(existingUser.Id);
            //Set These into jwtTokenVm
            jwtTokenVm.JwtToken = jwtToken;
            jwtTokenVm.RefreshToken = RefreshToken; //string.Empty;access Token for Register and RefreshToken For Login
            jwtTokenVm.Error = string.Empty;
            return jwtTokenVm;
        }      

        public async Task<JwtTokenVM> Register(RegisterDto registerDto)
        {
            var jwttokenVm = new JwtTokenVM();
            if (registerDto == null)
            {
                jwttokenVm.Error = "Invalid input";
                return jwttokenVm;
            }
            //if (string.IsNullOrEmpty(registerDto.UserName))
            //{
            //    jwttokenVm.Error = "User Name is required";
            //    return jwttokenVm;
            //}
            //if (string.IsNullOrEmpty(registerDto.Password))
            //{
            //    jwttokenVm.Error = "Password is required";
            //    return jwttokenVm;
            //}
            var validationResult = await _registerValidator.ValidateAsync(registerDto);
            if(!validationResult.IsValid)
            {
                jwttokenVm.Error = string.Join(",", validationResult.GetValidationError());
                return jwttokenVm;
            }

            var existingUser = await _userManager.FindByNameAsync(registerDto.Name);
            if (existingUser != null)
            {
                jwttokenVm.Error = "User Exist";
                return jwttokenVm;
            }
            else
            {
                //Check and Create Role
                if(!await _roleManager.RoleExistsAsync("Admin"))
                {
                    var roleResult = await _roleManager.CreateAsync(new IdentityRole("Admin"));
                    if(!roleResult.Succeeded)
                    {
                        jwttokenVm.Error = "Role Creation Failed";
                        return jwttokenVm;
                    }
                }
                var newUser = new ApplicationUser()
                {
                    FullName = registerDto.UserName,
                    UserName = registerDto.Name,
                    Email = registerDto.Email,
                    EmailConfirmed = true,
                    PhoneNumber = registerDto.PhoneNumber,
                    PhoneNumberConfirmed = true,
                    VendorId =Convert.ToInt32(registerDto.VendorId)
                };
                var identityResult = await _userManager.CreateAsync(newUser, registerDto.Password);
                if (identityResult.Errors.Any())
                {
                    //jwttokenVm.Error = string.Join(",", identityResult.Errors);
                    jwttokenVm.Error = string.Join(", ",identityResult.Errors.Select(x => x.Description));
                    return jwttokenVm;
                }
                var assigRoleResult = await _userManager.AddToRoleAsync(newUser,"Admin");
                if(!assigRoleResult.Succeeded)
                {
                    jwttokenVm.Error = "Role Assignment failed";
                    return jwttokenVm;
                }
                if (!identityResult.Succeeded)
                {
                    jwttokenVm.Error = "User Registration Failed";
                    return jwttokenVm;
                }

                //Generate Claims Identity
                var claimsIdentity = await  GnerateClaimsIdentity(newUser);
                //Generate AccessToken
                var jwtToken = GenerateAccessToken(claimsIdentity);
                //Generate RefereshToken
                var refreshToken =await GenerateRefreshToken(newUser.Id);
                //Set these into JwtTokenVm
                jwttokenVm.JwtToken = jwtToken;
                jwttokenVm.RefreshToken = refreshToken;
                jwttokenVm.Error = string.Empty;
                return jwttokenVm;
                //Set these into JwtTokenVm
                
            }
        }
        private async Task<string> GenerateRefreshToken(string UserId)
        {
            var existingRefreshToken = await _unitOfwork.RefreshTokenRepository.GetRefrehTokenbyUserId(UserId);
            if (existingRefreshToken != null)
            {
                _unitOfwork.RefreshTokenRepository.Delete(existingRefreshToken);
            }
            var newRefreshToken = new RefreshToken();
            newRefreshToken.Token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(62));
            //newRefreshToken.Id = Guid.NewGuid().ToString();
            newRefreshToken.UserId = UserId;
            //newRefreshToken.IssuedUtc = DateTime.UtcNow.AddMinutes(Convert.ToInt32(_jwtSettings.RefreshTokenExpiryMinutes));
            newRefreshToken.IssuedUtc = DateTime.UtcNow;
            newRefreshToken.ExpiresUtc = newRefreshToken.IssuedUtc.AddMinutes(
                Convert.ToInt32(_jwtSettings.RefreshTokenExpiryMinutes));
            _unitOfwork.RefreshTokenRepository.Create(newRefreshToken);
            await _unitOfwork.SaveChangesAsync();
            return newRefreshToken.Token;

        }

        private string GenerateAccessToken(ClaimsIdentity claimsIdentity)
        {
            var jwtToken = new JwtSecurityToken(
                _jwtSettings.Issuer,
                _jwtSettings.Audience,
                claimsIdentity.Claims,
                DateTime.UtcNow,
                DateTime.UtcNow.Add(TimeSpan.FromMinutes(_jwtSettings.AccessTokenExpiryMinutes)),
                new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.SigningKey)), SecurityAlgorithms.HmacSha512)
            );
            return new JwtSecurityTokenHandler().WriteToken(jwtToken);
        }

        private async Task<ClaimsIdentity>GnerateClaimsIdentity(ApplicationUser newUser)
        {
            //var secondfromUnixepoch = (DateTime.UtcNow -new DateTimeOffset(1970, 1, 1, 0, 0, 0, TimeSpan.Zero)).TotalSeconds;
            //var unixepochDatestr = ((long)Math.Round(secondfromUnixepoch)).ToString();
            var unixepochDatestr = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();
            List<Claim> claims = new List<Claim>();
            claims.Add(new Claim("usrId", newUser.Id));
            claims.Add(new Claim("email", newUser.Email));
            claims.Add(new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()));
            claims.Add(new Claim(JwtRegisteredClaimNames.Iat,unixepochDatestr, ClaimValueTypes.Integer64));
            if (!string.IsNullOrEmpty(newUser.FullName))
            {
                claims.Add(new Claim("name", newUser.FullName));
            }
            if (newUser.VendorId > 0)
            {
                claims.Add(new Claim("vendorId", newUser.VendorId.ToString()));
            }
            //Get User Roles
            var Roles = await _userManager.GetRolesAsync(newUser);
            foreach(var role in Roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }
            return new ClaimsIdentity(new GenericIdentity(newUser.UserName, "Token"), claims);
        }
        public async Task<JwtTokenVM> RefreshJwtToken(JwtTokenVM jwtTokenVm)
        {
            if (jwtTokenVm == null ||
                string.IsNullOrEmpty(jwtTokenVm.JwtToken) ||
                string.IsNullOrEmpty(jwtTokenVm.RefreshToken))
                return new JwtTokenVM { Error = "Invalid input" };

            var principal = GetPrincipalFromJwtToken(jwtTokenVm.JwtToken);
            var UserName = principal?.Identity?.Name;

            if (string.IsNullOrEmpty(UserName))
                return new JwtTokenVM { Error = "Username is required" };

            var existingUser = await _userManager.FindByNameAsync(UserName);

            if (existingUser == null)
                return new JwtTokenVM { Error = "User not found" };

            var lockedOut = await _userManager.IsLockedOutAsync(existingUser);

            if (lockedOut)
                return new JwtTokenVM { Error = "Account locked out" };

            var refreshTokenDb = await _unitOfwork.RefreshTokenRepository.GetRefrehTokenbyUserId(existingUser.Id);

            if (refreshTokenDb == null || refreshTokenDb.Token != jwtTokenVm.RefreshToken || DateTime.UtcNow > refreshTokenDb.ExpiresUtc)
                return new JwtTokenVM { Error = "Invalid input" };

            var claimsIdentity =await  GnerateClaimsIdentity(existingUser);
            var jwtToken = GenerateAccessToken(claimsIdentity);

            jwtTokenVm.JwtToken = jwtToken;
            jwtTokenVm.Error = string.Empty;

            return jwtTokenVm;
        }


        private ClaimsPrincipal GetPrincipalFromJwtToken(string jwtToken)
        {
            var tokenValidationParameters = new TokenValidationParameters
            {
                ClockSkew = TimeSpan.Zero,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.SigningKey)),
                ValidateIssuerSigningKey = true,
                ValidateIssuer = true,
                ValidIssuer = _jwtSettings.Issuer,
                //ValidAudiences = _jwtsettings.Audiences.Split(",").ToList<string>(), ek se jyada audience ke liye
                //ValidAudience = _Jwtsettings.Audiences,
                ValidAudience = _jwtSettings.Audience,
                ValidateLifetime = false // important
            };

            var tokenHandler = new JwtSecurityTokenHandler();

            var principal = tokenHandler.ValidateToken(jwtToken, tokenValidationParameters, out SecurityToken securityToken);

            var jwtSecurityToken = securityToken as JwtSecurityToken;

            if (jwtSecurityToken == null || !jwtSecurityToken.Header.Alg.Equals(
                    SecurityAlgorithms.HmacSha512,
                    StringComparison.InvariantCultureIgnoreCase))
                throw new SecurityTokenExpiredException();

            return principal;
        }

    }
}
