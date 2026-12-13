using SparePackaging.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SparePackaging.Domain.Interfaces
{
    public interface IRefreshTokenRepository:IRepository<RefreshToken>
    {
        Task<RefreshToken> GetRefrehTokenbyUserId(string UserId);

    }
}
