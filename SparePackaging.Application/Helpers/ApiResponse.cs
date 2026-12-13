using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace SparePackaging.Application.Helpers
{
    public  class ApiResponse
    {
        public  object? Data { get; set; }
        public int StatusCode { get; set; }
        public string? Title { get; set; }
        public string? Message { get; set; }
        public string? Description { get; set; }
        public ApiResponse(object? data, int statusCode, string? title, string? message, string? description) 
        {
            Data = data;
            Title = title;
            Message = message;
            StatusCode = statusCode;
            Description = description;
        }
        public override string ToString()
        {
            return JsonConvert.SerializeObject(this, Formatting.Indented);
        }
    }
    
}
