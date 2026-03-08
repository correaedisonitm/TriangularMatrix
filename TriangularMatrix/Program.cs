using TriangularMatrix.Backend;

Console.Write("Ingrese orden de la matriz: ");
int order = int.Parse(Console.ReadLine()!);

SquareMatrix matrix = new SquareMatrix(order);

// Print full matrix
matrix.PrintFullMatrix();

Console.WriteLine();

// Print lower triangular
matrix.PrintLowerTriangular();
