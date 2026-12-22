namespace SparePackaging.WebApp.Services.Interfaces
{

    public interface IService<TDto, TVm>
    {
        Task<IEnumerable<TVm>> GetAllAsync();
        Task<TVm?> GetAsync(int id);
        Task<bool> CreateAsync(TDto dto);
        Task<bool> UpdateAsync(TDto dto);
        Task<int> CountAsync();
        Task<int> CountAsync(string queryString);
    }
}

