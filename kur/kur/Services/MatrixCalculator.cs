using kur.Models;
using kur.Operations;

namespace kur.Services
{
    public class MatrixCalculator
    {
        private readonly Dictionary<string, IMatrixOperation> _operations;

        public MatrixCalculator()
        {
            _operations = new Dictionary<string, IMatrixOperation>
            {
                { "+", new AdditionOperation() },
                { "-", new SubtractionOperation() },
                { "*", new MultiplicationOperation() },
                { "*N", new MultiplyByNumberOperation() },
                { "T", new TransposeOperation() },
                { "det", new DeterminantOperation() }
            };
        }

        public IEnumerable<IMatrixOperation> GetAvailableOperations()
        {
            return _operations.Values;
        }

        public IMatrixOperation GetOperation(string symbol)
        {
            if (_operations.TryGetValue(symbol, out var operation))
                return operation;

            throw new ArgumentException($"Операция '{symbol}' не поддерживается");
        }

        public Matrix ExecuteOperation(string symbol, Matrix matrix1, Matrix matrix2)
        {
            var operation = GetOperation(symbol);
            return operation.Execute(matrix1, matrix2);
        }

        public bool CanExecuteOperation(string symbol, Matrix matrix1, Matrix matrix2)
        {
            if (!_operations.TryGetValue(symbol, out var operation))
                return false;

            return operation.CanExecute(matrix1, matrix2);
        }

        public string GetOperationError(string symbol, Matrix matrix1, Matrix matrix2)
        {
            if (!_operations.TryGetValue(symbol, out var operation))
                return $"Операция '{symbol}' не поддерживается";

            return operation.GetValidationError(matrix1, matrix2);
        }

        public Matrix CreateMatrix(int rows, int columns)
        {
            return new Matrix(rows, columns);
        }

        public Matrix ParseMatrixFromText(string text, int rows, int columns)
        {
            return Matrix.ParseFromText(text, rows, columns);
        }
    }
}
