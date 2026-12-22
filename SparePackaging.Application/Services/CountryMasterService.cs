using AutoMapper;
using SparePackaging.Application.IServices;
using SparePackaging.Application.ViewModels;
using SparePackaging.Domain.Interfaces;

namespace SparePackaging.Application.Services
{
    public class CountryMasterService : ICountryMasterService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CountryMasterService(IUnitOfWork unitOfWork,IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<CountryMasterVm>> GetCountriesAsync()
        {
            var countries = await _unitOfWork.CountryMaster.Get();

            return _mapper.Map<List<CountryMasterVm>>(countries.OrderBy(x => x.CountryName).ToList());
        }
    }
}