using System;
using System.Collections.Generic;
using System.Text;

namespace SalonBellaza.App.Services
{
    public class ApiException : Exception
    {
        public int StatusCode { get; }

        public ApiException(int statusCode, string message) : base(message)
        {
            StatusCode = statusCode;
        }
    }
}
