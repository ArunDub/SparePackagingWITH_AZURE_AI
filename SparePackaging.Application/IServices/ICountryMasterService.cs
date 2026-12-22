using SparePackaging.Application.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace SparePackaging.Application.IServices
{    
    public interface ICountryMasterService
    {
        Task<List<CountryMasterVm>> GetCountriesAsync();
    }
}
