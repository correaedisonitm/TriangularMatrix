namespace TriangularMatrix.Backend
{
    /// <summary>
    /// Represents a square matrix of order N.
    /// Each cell is filled with the formula: Cell[i][j] = i + j
    /// </summary>
    public class SquareMatrix
    {
        // Private field: stores the matrix data
        private int[,] _matrix;

        // Property: order N of the matrix
        public int Order { get; private set; }

        // Constructor: receives the order and fills the matrix
        public SquareMatrix(int order)
        {
            if (order <= 0)
                throw new ArgumentException("Order must be greater than zero.", nameof(order));

            Order = order;
            _matrix = new int[order, order];
            FillMatrix();
        }

        // Fill the matrix using the formula Cell[i][j] = i + j
        private void FillMatrix()
        {
            for (int i = 0; i < Order; i++)
                for (int j = 0; j < Order; j++)
                    _matrix[i, j] = i + j;
        }

        // Get value at position [i][j]
        public int GetValue(int i, int j)
        {
            return _matrix[i, j];
        }

        // Print the full matrix to console
        public void PrintFullMatrix()
        {
            for (int i = 0; i < Order; i++)
            {
                for (int j = 0; j < Order; j++)
                    Console.Write($"{_matrix[i, j],5}");
                Console.WriteLine();
            }
        }

        // Print only the lower triangular (j <= i)
        public void PrintLowerTriangular()
        {
            for (int i = 0; i < Order; i++)
            {
                for (int j = 0; j <= i; j++)
                    Console.Write($"{_matrix[i, j],5}");
                Console.WriteLine();
            }
        }
    }
}
