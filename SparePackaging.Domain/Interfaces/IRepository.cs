using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace SparePackaging.Domain.Interfaces
{
    public interface IRepository <Tmodel>where Tmodel:class 
    {
        public Task <IEnumerable<Tmodel>> Get() ;
        public Task <Tmodel?> Get(string vendorCode);
        public void  Create(Tmodel model);
        public void Update(Tmodel model);
        public void Delete(Tmodel model);
        Task<int> CountAsync();
        Task<int> CountAsync(Expression<Func<Tmodel, bool>> predicate);
    }
}
