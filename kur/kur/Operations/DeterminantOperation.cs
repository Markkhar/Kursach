using kur.Models;
using kur.Exceptions;

namespace kur.Operations
{
    public class DeterminantOperation : IMatrixOperation
    {
        public string Symbol => "det";
        public string Name => "Определитель";

        public bool CanExecute(Matrix matrix1, Matrix matrix2)
        {
            return matrix1 != null && matrix1.Rows == matrix1.Columns;
        }

        public string GetValidationError(Matrix matrix1, Matrix matrix2)
        {
            if (matrix1 == null)
                return "Матрица должна быть создана";

            if (matrix1.Rows != matrix1.Columns)
                return "Определитель можно вычислить только для квадратной матрицы";

            return string.Empty;
        }

        public Matrix Execute(Matrix matrix1, Matrix matrix2)
        {
            if (!CanExecute(matrix1, matrix2))
                throw new MatrixOperationException(Symbol, GetValidationError(matrix1, matrix2));

            double determinant = CalculateDeterminant(matrix1);
            
            // Возвращаем матрицу 1x1 с определителем
            var result = new Matrix(1, 1);
            result[0, 0] = determinant;

            return result;
        }

        private double CalculateDeterminant(Matrix matrix)
        {
            int n = matrix.Rows;
            
            if (n == 1)
                return matrix[0, 0];
            
            if (n == 2)
                return matrix[0, 0] * matrix[1, 1] - matrix[0, 1] * matrix[1, 0];
            
            // Разложение по первой строке для матриц большего размера
            double determinant = 0;
            for (int j = 0; j < n; j++)
            {
                double cofactor = matrix[0, j] * CalculateCofactor(matrix, 0, j);
                determinant += cofactor;
            }
            
            return determinant;
        }

        private double CalculateCofactor(Matrix matrix, int row, int col)
        {
            int sign = (row + col) % 2 == 0 ? 1 : -1;
            return sign * CalculateMinor(matrix, row, col);
        }

        private double CalculateMinor(Matrix matrix, int row, int col)
        {
            int n = matrix.Rows;
            var minor = new Matrix(n - 1, n - 1);
            
            int minorRow = 0, minorCol = 0;
            for (int i = 0; i < n; i++)
            {
                if (i == row) continue;
                minorCol = 0;
                for (int j = 0; j < n; j++)
                {
                    if (j == col) continue;
                    minor[minorRow, minorCol] = matrix[i, j];
                    minorCol++;
                }
                minorRow++;
            }
            
            return CalculateDeterminant(minor);
        }
    }
}
