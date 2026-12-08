namespace SalonBelleza.Logica.Exceptions;

// Regla de negocio violada. El middleware la convierte en HTTP 400
public class BusinessException : Exception
{
    public BusinessException(string message) : base(message)
    {
    }
}
