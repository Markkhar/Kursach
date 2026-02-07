using kur.Models;
using kur.Services;
using Guna.UI2.WinForms;

namespace kur
{
    public partial class Form1 : Form
    {
        private readonly MatrixCalculator _calculator;
        private Matrix? _matrix1;
        private Matrix? _matrix2;
        private Matrix? _resultMatrix;
        private (int row, int col) _currentPosition1 = (0, 0);
        private (int row, int col) _currentPosition2 = (0, 0);

        public Form1()
        {
            InitializeComponent();
            _calculator = new MatrixCalculator();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            InitializeDataGridViews();
            UpdatePositionInfo(1);
            UpdatePositionInfo(2);
        }

        private void InitializeDataGridViews()
        {
            // Initialize first DataGridView
            dataGridView1.ColumnCount = 1;
            dataGridView1.RowCount = 1;
            dataGridView1.Columns[0].Name = "0";
            dataGridView1.Rows[0].HeaderCell.Value = "0";

            // Initialize second DataGridView
            dataGridView2.ColumnCount = 1;
            dataGridView2.RowCount = 1;
            dataGridView2.Columns[0].Name = "0";
            dataGridView2.Rows[0].HeaderCell.Value = "0";

            // Initialize result DataGridView
            dataGridView3.ColumnCount = 1;
            dataGridView3.RowCount = 1;
            dataGridView3.Columns[0].Name = "0";
            dataGridView3.Rows[0].HeaderCell.Value = "0";
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void label3_Click(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            CreateMatrix(1);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            CreateMatrix(2);
        }

        private void CreateMatrix(int matrixNumber)
        {
            Guna.UI2.WinForms.Guna2TextBox sizeTextBox = matrixNumber == 1 ? textBox1 : textBox3;
            DataGridView dataGridView = matrixNumber == 1 ? dataGridView1 : dataGridView2;

            if (!int.TryParse(sizeTextBox.Text, out int size) || size <= 0)
            {
                ModernMessageBox.Show("Введите корректный размер матрицы (положительное число)", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                var matrix = _calculator.CreateMatrix(size, size);
                dataGridView.ColumnCount = size;
                dataGridView.RowCount = size;

                for (int i = 0; i < size; i++)
                {
                    dataGridView.Columns[i].Name = i.ToString();
                    dataGridView.Rows[i].HeaderCell.Value = i.ToString();
                    for (int j = 0; j < size; j++)
                    {
                        dataGridView[j, i].Value = matrix[i, j];
                    }
                }

                if (matrixNumber == 1)
                {
                    _matrix1 = matrix;
                    _currentPosition1 = (0, 0);
                }
                else
                {
                    _matrix2 = matrix;
                    _currentPosition2 = (0, 0);
                }

                // Очищаем текстовое поле для ввода элементов
                Guna.UI2.WinForms.Guna2TextBox elementsTextBox = matrixNumber == 1 ? textBox2 : textBox4;
                elementsTextBox.Clear();
            }
            catch (Exception ex)
            {
                ModernMessageBox.Show($"Ошибка при создании матрицы: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            FillMatrixFromTextBox(1);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            FillMatrixFromTextBox(2);
        }

        private void FillMatrixFromTextBox(int matrixNumber)
        {
            Guna.UI2.WinForms.Guna2TextBox elementsTextBox = matrixNumber == 1 ? textBox2 : textBox4;
            DataGridView dataGridView = matrixNumber == 1 ? dataGridView1 : dataGridView2;

            if (dataGridView.ColumnCount == 0 || dataGridView.RowCount == 0)
            {
                ModernMessageBox.Show("Сначала создайте матрицу", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Matrix matrix;
            (int row, int col) currentPosition;
            
            if (matrixNumber == 1)
            {
                if (_matrix1 == null)
                {
                    ModernMessageBox.Show("Матрица 1 не создана", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                matrix = _matrix1;
                currentPosition = _currentPosition1;
            }
            else
            {
                if (_matrix2 == null)
                {
                    ModernMessageBox.Show("Матрица 2 не создана", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                matrix = _matrix2;
                currentPosition = _currentPosition2;
            }

            if (string.IsNullOrWhiteSpace(elementsTextBox.Text))
            {
                ModernMessageBox.Show("Введите значение элемента", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                double value = double.Parse(elementsTextBox.Text.Trim());
                
                // Устанавливаем значение в матрицу и в DataGridView
                matrix[currentPosition.row, currentPosition.col] = value;
                dataGridView[currentPosition.col, currentPosition.row].Value = value;
                
                // Переходим к следующей позиции
                currentPosition.col++;
                if (currentPosition.col >= matrix.Columns)
                {
                    currentPosition.col = 0;
                    currentPosition.row++;
                }
                
                // Проверяем, заполнена ли матрица
                if (currentPosition.row >= matrix.Rows)
                {
                    ModernMessageBox.Show("Матрица полностью заполнена!", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    currentPosition = (0, 0); // Сбрасываем позицию
                }
                
                // Обновляем позицию
                if (matrixNumber == 1)
                    _currentPosition1 = currentPosition;
                else
                    _currentPosition2 = currentPosition;
                
                // Очищаем поле ввода
                elementsTextBox.Clear();
                elementsTextBox.Focus();
                
                // Обновляем информацию о текущей позиции
                UpdatePositionInfo(matrixNumber);
            }
            catch (FormatException)
            {
                ModernMessageBox.Show("Введите корректное целое число", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ClearMatrix(1);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            ClearMatrix(2);
        }

        private void UpdatePositionInfo(int matrixNumber)
        {
            Matrix? matrix;
            (int row, int col) currentPosition;
            Label label = matrixNumber == 1 ? label1 : label4;
            
            if (matrixNumber == 1)
            {
                matrix = _matrix1;
                currentPosition = _currentPosition1;
            }
            else
            {
                matrix = _matrix2;
                currentPosition = _currentPosition2;
            }
            
            if (matrix != null)
            {
                int totalElements = matrix.Rows * matrix.Columns;
                int currentElement = currentPosition.row * matrix.Columns + currentPosition.col;
                
                if (currentPosition.row >= matrix.Rows)
                {
                    label.Text = "Матрица полностью заполнена";
                }
                else
                {
                    label.Text = $"Введите элемент [{currentPosition.row},{currentPosition.col}] ({currentElement + 1}/{totalElements})";
                }
            }
        }

        private void ClearMatrix(int matrixNumber)
        {
            DataGridView dataGridView = matrixNumber == 1 ? dataGridView1 : dataGridView2;
            Guna.UI2.WinForms.Guna2TextBox elementsTextBox = matrixNumber == 1 ? textBox2 : textBox4;

            for (int i = 0; i < dataGridView.RowCount; i++)
            {
                for (int j = 0; j < dataGridView.ColumnCount; j++)
                {
                    dataGridView[j, i].Value = 0;
                }
            }

            elementsTextBox.Clear();

            if (matrixNumber == 1)
            {
                _matrix1?.Fill(0);
                _currentPosition1 = (0, 0);
            }
            else
            {
                _matrix2?.Fill(0);
                _currentPosition2 = (0, 0);
            }
            
            UpdatePositionInfo(matrixNumber);
        }

        private void button11_Click(object sender, EventArgs e)
        {
            ModernMessageBox.Show("Дополнительная операция", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void button12_Click(object sender, EventArgs e)
        {
            // Проверяем, какие матрицы нужны для операции
            string operation = GetSelectedOperation();
            bool needsSecondMatrix = operation != "*N" && operation != "T" && operation != "det";
            
            if (_matrix1 == null || (needsSecondMatrix && _matrix2 == null))
            {
                string required = needsSecondMatrix ? "обе матрицы" : "матрицу";
                ModernMessageBox.Show($"Сначала создайте и заполните {required}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            PerformOperation(operation);
        }

        private string GetSelectedOperation()
        {
            if (radioButtonAdd.Checked)
                return "+";
            else if (radioButtonSubtract.Checked)
                return "-";
            else if (radioButtonMultiply.Checked)
                return "*";
            else if (radioButtonMultiplyByNumber.Checked)
                return "*N";
            else if (radioButtonTranspose.Checked)
                return "T";
            else if (radioButtonDeterminant.Checked)
                return "det";
            else
                return "+"; // По умолчанию сложение
        }

        private void PerformOperation(string operation)
        {
            // Проверяем, какие матрицы нужны для операции
            bool needsSecondMatrix = operation != "*N" && operation != "T" && operation != "det";
            
            if (_matrix1 == null || (needsSecondMatrix && _matrix2 == null))
            {
                string required = needsSecondMatrix ? "обе матрицы" : "матрицу";
                ModernMessageBox.Show($"Сначала создайте и заполните {required}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                Matrix? matrix2 = null;
                
                // Для операций, требующих вторую матрицу
                if (needsSecondMatrix)
                {
                    matrix2 = _matrix2;
                }
                // Для умножения на число
                else if (operation == "*N")
                {
                    if (string.IsNullOrWhiteSpace(textBoxNumber.Text))
                    {
                        ModernMessageBox.Show("Введите число для умножения", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    
                    if (!double.TryParse(textBoxNumber.Text, out double number))
                    {
                        ModernMessageBox.Show("Введите корректное число", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    
                    // Создаем матрицу 1x1 с числом
                    matrix2 = new Matrix(1, 1);
                    matrix2[0, 0] = number;
                }
                
                if (!_calculator.CanExecuteOperation(operation, _matrix1, matrix2))
                {
                    string error = _calculator.GetOperationError(operation, _matrix1, matrix2);
                    ModernMessageBox.Show(error, "Ошибка операции", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                _resultMatrix = _calculator.ExecuteOperation(operation, _matrix1, matrix2);
                DisplayResult();
            }
            catch (Exception ex)
            {
                ModernMessageBox.Show($"Ошибка при выполнении операции: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DisplayResult()
        {
            if (_resultMatrix == null) return;

            int rows = _resultMatrix.Rows;
            int columns = _resultMatrix.Columns;
            dataGridView3.ColumnCount = columns;
            dataGridView3.RowCount = rows;

            for (int i = 0; i < rows; i++)
            {
                dataGridView3.Rows[i].HeaderCell.Value = i.ToString();
                for (int j = 0; j < columns; j++)
                {
                    if (i == 0)
                        dataGridView3.Columns[j].Name = j.ToString();
                    dataGridView3[j, i].Value = _resultMatrix[i, j];
                }
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            // Optional: Validate input in real-time
        }
    }
}
