namespace UserApi.Exceptions;

public sealed class InvalidCredentialsException : Exception
{
    public InvalidCredentialsException()
        : base("El correo o la contraseña son incorrectos.")
    {
    }
}
