namespace SalonBellaza.App.Services
{
    // Error devuelto por la API (400, 404, 500...) con el mensaje ya legible para el usuario
    public class ApiException : Exception
    {
        public int StatusCode { get; }

        public ApiException(int statusCode, string message) : base(message)
        {
            StatusCode = statusCode;
        }
    }
}
