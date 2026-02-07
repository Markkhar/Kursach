using kur.Models;
using kur.Exceptions;

namespace kur.Operations
{
    public class MultiplyByNumberOperation : IMatrixOperation
    {
        public string Symbol => "*N";
        public string Name => "Умножение на число";

        public bool CanExecute(Matrix matrix1, Matrix matrix2)
        {
            return matrix1 != null;
        }

        public string GetValidationError(Matrix matrix1, Matrix matrix2)
        {
            if (matrix1 == null)
                return "Матрица должна быть создана";

            return string.Empty;
        }

        public Matrix Execute(Matrix matrix1, Matrix matrix2)
        {
            if (!CanExecute(matrix1, matrix2))
                throw new MatrixOperationException(Symbol, GetValidationError(matrix1, matrix2));

            // matrix2 содержит число для умножения в позиции [0,0]
            double number = matrix2 != null ? matrix2[0, 0] : 0;
            var result = new Matrix(matrix1.Rows, matrix1.Columns);

            for (int i = 0; i < matrix1.Rows; i++)
            {
                for (int j = 0; j < matrix1.Columns; j++)
                {
                    result[i, j] = matrix1[i, j] * number;
                }
            }

            return result;
        }
    }
}
