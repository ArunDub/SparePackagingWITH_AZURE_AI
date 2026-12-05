using System;
using System.Collections.Generic;
using System.Text;

namespace SparePackaging.Domain.Interfaces
{
    public interface IRepository <Tmodel>where Tmodel:class 
    {
        public Task <IEnumerable<Tmodel>> Get() ;
        public Task <Tmodel?> Get(int Id);
        public void  Create(Tmodel model);
        public void Update(Tmodel model); 
    }
}
