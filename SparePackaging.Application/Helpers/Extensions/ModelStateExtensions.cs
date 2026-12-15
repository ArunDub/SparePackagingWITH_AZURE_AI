using Microsoft.AspNetCore.Mvc.ModelBinding;
//using System.ComponentModel.DataAnnotations;
using FluentValidation.Results;
namespace SparePackaging.Application.Helpers.Extensions
{
    public static class ModelStateExtensions
    {
        public static List<string> GetModelStateError(this ModelStateDictionary dictionary)
        {
            var errors = dictionary.SelectMany(x => x.Value.Errors).Select(x => x.ErrorMessage).ToList();
            return errors;
        }
        //Fluent Validation
        public static List<string> GetValidationError(this ValidationResult result)
        {
            var errors = result.Errors.Select(x => x.ErrorMessage).ToList();
            return errors;
        }

    }
}
