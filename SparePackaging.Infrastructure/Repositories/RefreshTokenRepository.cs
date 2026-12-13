using Microsoft.EntityFrameworkCore;
using SparePackaging.Domain.Interfaces;
using SparePackaging.Domain.Models;
using SparePackaging.Infrastructure.AppdbContext;
using System;
using System.Collections.Generic;
using System.Text;

namespace SparePackaging.Infrastructure.Repositories
{
    public class RefreshTokenRepository : Repository<RefreshToken>, IRefreshTokenRepository
    {
        public RefreshTokenRepository(AppDbcontext context) : base(context)
        {
        }

        public async Task<RefreshToken> GetRefrehTokenbyUserId(string UserId)
        {
            return await _context.RefreshToken.Where(x => x.UserId == UserId).FirstOrDefaultAsync();
        }
    }
}
