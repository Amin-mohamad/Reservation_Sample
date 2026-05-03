namespace ReservationSystem.Core.Exceptions
{
    // Business Exception  Use In Global Exception For Create Message
    public class BusinessException : Exception
    {
        public string? Code { get; }

        public BusinessException(string message, string? code = null) : base(message)
        {
            Code = code;
        }
    }
}
