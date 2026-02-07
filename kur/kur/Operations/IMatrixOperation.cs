using kur.Models;

namespace kur.Operations
{
    public interface IMatrixOperation
    {
        string Symbol { get; }
        string Name { get; }
        Matrix Execute(Matrix matrix1, Matrix matrix2);
        bool CanExecute(Matrix matrix1, Matrix matrix2);
        string GetValidationError(Matrix matrix1, Matrix matrix2);
    }
}
