using Microsoft.AspNetCore.Mvc.ModelBinding;
using System;
using System.Collections.Generic;
using System.Text;

namespace SparePackaging.Application.Helpers.Extensions
{
    public static class ModelStateExtensions
    {
        public static List<string>GetModelStateError(this ModelStateDictionary dictionary)
        {
            var errors = dictionary.SelectMany(x => x.Value.Errors).Select(x => x.ErrorMessage).ToList();
            return errors;
        }
    }
}   
