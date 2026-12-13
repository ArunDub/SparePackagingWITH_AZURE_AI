using System;
using System.Collections.Generic;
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
    }
}
