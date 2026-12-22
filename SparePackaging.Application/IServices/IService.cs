using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace SparePackaging.Application.IServices
{
    public interface IService<Tmodel,Tdto,Tvm>where Tmodel:class
    {
        public Task<List<Tvm>> GetAllAsync();
        public Task<Tvm> GetAsync(string id);
        public Task<Tvm> CreateAsync(Tdto dto); 
        public Task<Tvm> UpdateAsync(Tdto dto);
        public Task<int> CountAsync();
        public Task<int> CountAsync(Expression<Func<Tmodel, bool>> Predicate);

    }
}
