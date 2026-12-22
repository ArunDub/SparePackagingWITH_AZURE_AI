using AutoMapper;
using Microsoft.AspNetCore.Http.Features.Authentication;
using Microsoft.Extensions.Hosting;
using SparePackaging.Application.IServices;
using SparePackaging.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq.Expressions;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace SparePackaging.Application.Services
{
    public class Service<Tmodel, Tdto, Tvm> : IService<Tmodel, Tdto, Tvm> where Tmodel : class
    {
        protected readonly IUnitOfWork _unitOfwork;
        protected readonly IMapper _mapper;
        protected readonly IRepository<Tmodel> _repository;

        public Service(IUnitOfWork unitOfwork, IMapper mapper, IRepository<Tmodel> repository)
        {
            _unitOfwork = unitOfwork;
            _mapper = mapper;
            _repository = repository;
        }
        public async Task<List<Tvm>> GetAllAsync()
        {
            var models = await _repository.Get();
            if(models==null|| models.Count()<=0)
            {
                return null;
            }
            else
            {
                var vms = _mapper.Map<List<Tvm>>(models);
                return vms;
            }
        }

        public async Task<Tvm> GetAsync(string id)
        {
            var model =await _repository.Get(id);
            if(model == null)
            {
                return default;
            }
            else
            {
                var vm = _mapper.Map<Tvm>(model);
                return vm; 
            }
        }
        public async Task<Tvm> CreateAsync(Tdto dto)
        {
            if(dto==null)
            {
                return default;
            }
            var model = _mapper.Map<Tmodel>(dto);
            _repository.Create(model);
            var rowsAffected =await _unitOfwork.SaveChangesAsync();
            if(rowsAffected<=0)
            {
                return default;
            }
            var createdDto = _mapper.Map<Tvm>(dto);
            return createdDto;
        }       

        public async Task<Tvm> UpdateAsync(Tdto dto)
        {
            if(dto==null)
            {
                return default;
            }
            var model = _mapper.Map<Tmodel>(dto);
            _repository.Update(model);
           var rowAffected= await _unitOfwork.SaveChangesAsync();
            if(rowAffected<=0)
            {
                return default;
            }
            var createdDto = _mapper.Map<Tvm>(model);
            return createdDto;
        }

        public async Task<int>CountAsync()
         {
          int count  = await _repository.CountAsync();
            return count;
        }

       public async Task<int> CountAsync(Expression<Func<Tmodel, bool>> Predicate)
        {
            var count = await _repository.CountAsync(Predicate);
            return count;
        }
    }
}
