namespace Event.Core.Exceptions;

public class Care4MeException :Exception
{
    public int Code { get;}
    
    public Care4MeException(int code, string message) : base(message)
    {
        Code = code;
    }
}