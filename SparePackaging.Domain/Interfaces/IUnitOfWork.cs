using SparePackaging.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace SparePackaging.Domain.Interfaces
{
    public  interface IUnitOfWork:IDisposable 
    {
        //yahan Interface ka naam dena hai
        IVendorMaster VendorMaster{ get; }
        IVendorItem VendorItem  { get; }
        public IRefreshTokenRepository RefreshTokenRepository { get; }
        ICountryMaster CountryMaster { get; }
        public IPackagingMaster PackagingMaster { get; }

        Task<int> SaveChangesAsync();
    }
}
