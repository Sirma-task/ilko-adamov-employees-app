namespace EmployeesApp.Application.Exceptions
{
    public class InvalidCsvFormatException : Exception
    {
        public InvalidCsvFormatException() { }

        public InvalidCsvFormatException(string message) : base(message) { }

        public InvalidCsvFormatException(string message, Exception innerException) : base(message, innerException) { }
    }
}
