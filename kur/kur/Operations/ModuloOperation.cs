using kur.Models;
using kur.Exceptions;

namespace kur.Operations
{
    public class ModuloOperation : IMatrixOperation
    {
        public string Symbol => "%";
        public string Name => "Остаток от деления";

        public bool CanExecute(Matrix matrix1, Matrix matrix2)
        {
            return matrix1 != null && matrix2 != null && 
                   matrix1.Rows == matrix2.Rows && 
                   matrix1.Columns == matrix2.Columns;
        }

        public string GetValidationError(Matrix matrix1, Matrix matrix2)
        {
            if (matrix1 == null || matrix2 == null)
                return "Обе матрицы должны быть созданы";

            if (matrix1.Rows != matrix2.Rows || matrix1.Columns != matrix2.Columns)
                return $"Матрицы должны быть одинакового размера. Матрица 1: {matrix1.Rows}x{matrix1.Columns}, Матрица 2: {matrix2.Rows}x{matrix2.Columns}";

            return string.Empty;
        }

        public Matrix Execute(Matrix matrix1, Matrix matrix2)
        {
            if (!CanExecute(matrix1, matrix2))
                throw new MatrixOperationException(Symbol, GetValidationError(matrix1, matrix2));

            var result = new Matrix(matrix1.Rows, matrix1.Columns);

            for (int i = 0; i < matrix1.Rows; i++)
            {
                for (int j = 0; j < matrix1.Columns; j++)
                {
                    if (matrix2[i, j] != 0)
                        result[i, j] = matrix1[i, j] % matrix2[i, j];
                    else
                        result[i, j] = 0; // Избегаем деления на ноль
                }
            }

            return result;
        }
    }
}
