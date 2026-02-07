using kur.Models;
using kur.Exceptions;

namespace kur.Operations
{
    public class TransposeOperation : IMatrixOperation
    {
        public string Symbol => "T";
        public string Name => "Транспонирование";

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

            var result = new Matrix(matrix1.Columns, matrix1.Rows);

            for (int i = 0; i < matrix1.Rows; i++)
            {
                for (int j = 0; j < matrix1.Columns; j++)
                {
                    result[j, i] = matrix1[i, j];
                }
            }

            return result;
        }
    }
}
