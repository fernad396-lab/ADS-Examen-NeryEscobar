namespace SalonBelleza.Logica.Exceptions;

// El middleware la convierte en HTTP 404
public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message)
    {
    }
}
