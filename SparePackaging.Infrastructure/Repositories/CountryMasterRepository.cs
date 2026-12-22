using SparePackaging.Domain.Interfaces;
using SparePackaging.Domain.Models;
using SparePackaging.Infrastructure.AppdbContext;

namespace SparePackaging.Infrastructure.Repositories
{
    public class CountryMasterRepository: Repository<CountryMaster>, ICountryMaster
    {
        public CountryMasterRepository(AppDbcontext context): base(context)
        {
        }
    }
}