namespace kur.Exceptions
{
    public class MatrixException : Exception
    {
        public MatrixException() : base() { }
        public MatrixException(string message) : base(message) { }
        public MatrixException(string message, Exception innerException) : base(message, innerException) { }
    }

    public class MatrixSizeException : MatrixException
    {
        public MatrixSizeException() : base() { }
        public MatrixSizeException(string message) : base(message) { }
        public MatrixSizeException(string message, Exception innerException) : base(message, innerException) { }
    }

    public class MatrixOperationException : MatrixException
    {
        public string OperationSymbol { get; }

        public MatrixOperationException(string operationSymbol) : base()
        {
            OperationSymbol = operationSymbol;
        }

        public MatrixOperationException(string operationSymbol, string message) : base(message)
        {
            OperationSymbol = operationSymbol;
        }

        public MatrixOperationException(string operationSymbol, string message, Exception innerException) : base(message, innerException)
        {
            OperationSymbol = operationSymbol;
        }
    }

    public class MatrixParseException : MatrixException
    {
        public MatrixParseException() : base() { }
        public MatrixParseException(string message) : base(message) { }
        public MatrixParseException(string message, Exception innerException) : base(message, innerException) { }
    }
}
