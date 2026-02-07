using kur.Exceptions;
using System.Text;

namespace kur.Models
{
    public class Matrix
    {
        private readonly double[,] _data;

        public int Rows { get; }
        public int Columns { get; }

        public Matrix(int rows, int columns)
        {
            if (rows <= 0 || columns <= 0)
                throw new MatrixSizeException("Размеры матрицы должны быть положительными числами");

            Rows = rows;
            Columns = columns;
            _data = new double[rows, columns];
        }

        public Matrix(double[,] data)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            Rows = data.GetLength(0);
            Columns = data.GetLength(1);
            _data = (double[,])data.Clone();
        }

        public double this[int row, int column]
        {
            get
            {
                ValidateIndices(row, column);
                return _data[row, column];
            }
            set
            {
                ValidateIndices(row, column);
                _data[row, column] = value;
            }
        }

        private void ValidateIndices(int row, int column)
        {
            if (row < 0 || row >= Rows || column < 0 || column >= Columns)
                throw new IndexOutOfRangeException("Индексы выходят за пределы матрицы");
        }

        public static Matrix ParseFromText(string text, int rows, int columns)
        {
            if (string.IsNullOrWhiteSpace(text))
                throw new MatrixParseException("Текст не может быть пустым");

            string[] elements = text.Split(new[] { ' ', ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
            
            if (elements.Length != rows * columns)
                throw new MatrixParseException($"Ожидается {rows * columns} элементов для матрицы {rows}x{columns}");

            var matrix = new Matrix(rows, columns);
            
            try
            {
                int index = 0;
                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < columns; j++)
                    {
                        matrix[i, j] = double.Parse(elements[index++]);
                    }
                }
            }
            catch (FormatException)
            {
                throw new MatrixParseException("Все элементы должны быть числами");
            }

            return matrix;
        }

        public Matrix Clone()
        {
            return new Matrix(_data);
        }

        public void Fill(int value = 0)
        {
            for (int i = 0; i < Rows; i++)
            {
                for (int j = 0; j < Columns; j++)
                {
                    _data[i, j] = value;
                }
            }
        }

        public override string ToString()
        {
            var sb = new StringBuilder();
            for (int i = 0; i < Rows; i++)
            {
                for (int j = 0; j < Columns; j++)
                {
                    sb.Append(_data[i, j]);
                    if (j < Columns - 1) sb.Append("\t");
                }
                if (i < Rows - 1) sb.AppendLine();
            }
            return sb.ToString();
        }

        public double[,] ToArray()
        {
            return (double[,])_data.Clone();
        }
    }
}
