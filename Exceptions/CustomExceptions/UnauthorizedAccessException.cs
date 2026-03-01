namespace MyWebApi.Exceptions.CustomExceptions
{
    public class UnauthorizedAccessException : Exception
    {
        public UnauthorizedAccessException(string message) : base(message) { }
}
}
