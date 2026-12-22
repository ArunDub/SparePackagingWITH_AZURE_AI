using SparePackaging.Application.ViewModels;

namespace SparePackaging.WebApp.Services.Interfaces
{
    public interface ICountryMasterService
    {
        Task<IEnumerable<CountryMasterVm>> GetCountriesAsync();
    }
}