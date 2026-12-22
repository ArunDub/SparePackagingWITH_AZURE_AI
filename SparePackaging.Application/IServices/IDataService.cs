using System;
using System.Collections.Generic;
using System.Text;

namespace SparePackaging.Application.IServices
{
    public interface IDataService
    {
        IVendorItemService VendorItemService { get; }
        IVendorMasterRepository VendorMasterService { get; }
        IPackagingService PackagingService { get; }
        ICountryMasterService CountryMasterService { get; }
    }
}
