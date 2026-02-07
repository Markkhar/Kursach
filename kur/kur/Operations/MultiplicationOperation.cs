using kur.Models;
using kur.Exceptions;

namespace kur.Operations
{
    public class MultiplicationOperation : IMatrixOperation
    {
        public string Symbol => "*";
        public string Name => "Умножение матриц";

        public bool CanExecute(Matrix matrix1, Matrix matrix2)
        {
            return matrix1 != null && matrix2 != null && 
                   matrix1.Columns == matrix2.Rows;
        }

        public string GetValidationError(Matrix matrix1, Matrix matrix2)
        {
            if (matrix1 == null || matrix2 == null)
                return "Обе матрицы должны быть созданы";

            if (matrix1.Columns != matrix2.Rows)
                return $"Количество столбцов первой матрицы ({matrix1.Columns}) должно быть равно количеству строк второй матрицы ({matrix2.Rows})";

            return string.Empty;
        }

        public Matrix Execute(Matrix matrix1, Matrix matrix2)
        {
            if (!CanExecute(matrix1, matrix2))
                throw new MatrixOperationException(Symbol, GetValidationError(matrix1, matrix2));

            var result = new Matrix(matrix1.Rows, matrix2.Columns);

            for (int i = 0; i < matrix1.Rows; i++)
            {
                for (int j = 0; j < matrix2.Columns; j++)
                {
                    result[i, j] = 0;
                    for (int k = 0; k < matrix1.Columns; k++)
                    {
                        result[i, j] += matrix1[i, k] * matrix2[k, j];
                    }
                }
            }

            return result;
        }
    }
}
