using SparePackaging.Application.Dtos;
using SparePackaging.Application.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace SparePackaging.Application.IServices
{
    public interface IAuthService 
    {
        Task<JwtTokenVM> Register(RegisterDto registerDto);
        Task<JwtTokenVM> Login(LoginDto LoginDto);
        Task<JwtTokenVM> RefreshJwtToken(JwtTokenVM jwtTokenVm);
    }
}
