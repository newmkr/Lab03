namespace Lab03
{
	internal class Program
	{
		static void Main(string[] args)
		{
			Console.WriteLine("Лабораторная работа 03. Выполнил студент 6104-020302D Круглов Данил");
			int option;
			do
			{
				Console.WriteLine("Меню программы - введите номер задания");
				Console.WriteLine("1 - \"Ввод и обработка матриц\"");
				Console.WriteLine("2 - \"Перевод из двоичной системы счисления в десятичную\"");
				Console.WriteLine();
				Console.WriteLine("0 - Завершение работы");
				option = GetOption(0, 2);

				switch (option)
				{
					case 1: Task1(); break;
					case 2: Task2(); break;
				}
				if (option != 0)
				{
					Console.WriteLine();
					Console.WriteLine("Нажмите любую клавишу для продолжения...");
					Console.ReadKey();
					Console.Clear();
				}

			} while (option != 0);
		}

		static void Task1()
		{
			Console.WriteLine("Задание 1 - \"Ввод и обработка матриц\"");
			Console.WriteLine("Текст задания:\nНаписать программу, осуществляющую ввод и обработку целочисленных квадратных матриц.\nРазмер матрицы запросить у пользователя.\nВвод исходных мытриц осуществляется с клавиатуры, вывод результатов обработки производится на консоль.\nВ программе должны выполняться следующие действия над матрицами:\n- сложение,\n- вычитание,\n- умножение,\n- умножение на число;\n- сравнить на равенство.\nПри возникновении ошибок должны выводиться соответствующие сообщения.\nТекст и формат сообщений придумайте самостоятельно.");
			Console.WriteLine("\nВыберите опцию:");
			Console.WriteLine("1 - Работа с квадратными матрицами");
			Console.WriteLine("2 - Работа с матрицами произвольного размера");
			int option = GetOption(1, 2);
			bool squareMatrices = option == 1;
			int[,] matrix_a = InputSizeAndMatrix("A", squareMatrices); // Any size
			int[,] matrix_b = InputSizeAndMatrix("B", squareMatrices, matrix_a.GetLength(1)); // Matrix b columns same as metrix a rows
			Console.WriteLine("Введите целочисленный скаляр, на который будет умножена матрица A:");
			int scalar = Convert.ToInt32(Console.ReadLine());
			Console.WriteLine();
			PrintMatrix(matrix_a, "A");
			PrintMatrix(matrix_b, "B");

			// Sum & Diff
			if (matrix_a.GetLength(0) == matrix_b.GetLength(0) && matrix_a.GetLength(1) == matrix_b.GetLength(1))
			{
				int[,] matrix_sum = new int[matrix_a.GetLength(0), matrix_a.GetLength(1)];
				int[,] matrix_difference = new int[matrix_a.GetLength(0), matrix_a.GetLength(1)];
				for (int row = 0; row < matrix_sum.GetLength(0); row++) // Performing both operations in a single loop
				{
					for (int column = 0; column < matrix_sum.GetLength(1); column++)
					{
						matrix_sum[row, column] = matrix_a[row, column] + matrix_b[row, column];
						matrix_difference[row, column] = matrix_a[row, column] - matrix_b[row, column];
					}
				}
				PrintMatrix(matrix_sum, "A + B");
				PrintMatrix(matrix_difference, "A - B");
			}
			else
			{
				Console.WriteLine("Размеры матриц не равны, сумма и разность не будут вычислены.");
				Console.WriteLine();
			}

			// Matrix * number
			int[,] matrix_scaled = new int[matrix_a.GetLength(0), matrix_a.GetLength(1)];
			for (int row = 0; row < matrix_a.GetLength(0); row++)
			{
				for (int column = 0; column < matrix_a.GetLength(1); column++)
				{
					matrix_scaled[row, column] = matrix_a[row, column] * scalar;
				}
			}
			PrintMatrix(matrix_scaled, "A * " + Convert.ToString(scalar));

			// Matrix * Matrix
			if (matrix_a.GetLength(1) == matrix_b.GetLength(0))
			{
				int[,] product = new int[matrix_a.GetLength(0), matrix_b.GetLength(1)]; // Filled with zeroes already
				for (int aRow = 0; aRow < matrix_a.GetLength(0); aRow++)
				{
					for (int bColumn = 0; bColumn < matrix_b.GetLength(1); bColumn++)
					{
						for (int aColumn = 0; aColumn < matrix_a.GetLength(1); aColumn++)
						{
							product[aRow, bColumn] += matrix_a[aRow, aColumn] * matrix_b[aColumn, bColumn];
						}
					}
				}
				PrintMatrix(product, "A * B");
			}
			else
			{
				Console.WriteLine("Количество столбцов в первой матрице не равно количеству строк во второй матрице, умножение матриц не будет выполнено.");
				Console.WriteLine();
			}

			// Equality
			if (matrix_a.GetLength(0) == matrix_b.GetLength(0) && matrix_a.GetLength(1) == matrix_b.GetLength(1))
			{
				int row = 0;
				int column = 0;
				while (row < matrix_a.GetLength(0) && matrix_a[row, column] == matrix_b[row, column]) // Column by column -> row by row
				{
					column++;
					if (column >= matrix_b.GetLength(1))
					{
						column = 0;
						row++;
					}
				}
				if (row >= matrix_b.GetLength(0))
				{
					// Out of bounds thus no inequal elements found.
					Console.WriteLine("Матрицы равны.");
				}
				else
				{
					Console.WriteLine("Матрицы не равны.");
				}
			}
			else
			{
				Console.WriteLine("Матрицы не равны, т.к. отличаются размерами.");
			}
		}

		static int GetOption(int lowBound, int highBound)
		{
			int option;
			do
			{
				option = Convert.ToInt32(Console.ReadLine());
			} while (option < lowBound || highBound < option);
			return option;
		}

		static int[,] InputSizeAndMatrix(string name, bool isSquare) // Size is not bound
		{
			Console.WriteLine("### Матрица {0}: ###", name);
			int rows, columns;
			if (isSquare)
			{
				Console.WriteLine("Введите размер квадратной матрицы:");
				int size = Convert.ToInt32(Console.ReadLine());
				columns = size;
				rows = size;
			}
			else
			{
				Console.WriteLine("Введите количество строк матрицы:");
				rows = Convert.ToInt32(Console.ReadLine());
				Console.WriteLine("Введите количество столбцов матрицы:");
				columns = Convert.ToInt32(Console.ReadLine());
			}
			return InputMatrixPredeterminedSize(name, rows, columns);
		}

		static int[,] InputSizeAndMatrix(string name, bool isSquare, int rowsOverride) // For when height is bound so theat the two matrices can be multiplied
		{
			Console.WriteLine("### Матрица {0}: ###", name);
			int rows, columns;
			if (isSquare)
			{
				Console.WriteLine("Был автоматически выбран размер квадратной матрицы: {0}", rowsOverride);
				columns = rowsOverride;
				rows = rowsOverride;
			}
			else
			{
				Console.WriteLine("Было автоматически выбрано количество строк матрицы: {0}", rowsOverride);
				rows = rowsOverride;
				Console.WriteLine("Введите количество столбцов матрицы:");
				columns = Convert.ToInt32(Console.ReadLine());
			}
			return InputMatrixPredeterminedSize(name, rows, columns);
		}

		static int[,] InputMatrixPredeterminedSize(string name, int rows, int columns)
		{
			int[,] matrix = new int[rows, columns];
			Console.WriteLine("Примечание: матрица заполняется слева направо, сверху вниз.");
			Console.WriteLine("---Начало заполнения матрицы---");
			for (int row = 0; row < rows; row++)
			{
				for (int column = 0; column < columns; column++)
				{
					Console.WriteLine("Введите {0}[{1},{2}]:", name, row + 1, column + 1); // Start counting from 1 so more scientific
					matrix[row, column] = Convert.ToInt32(Console.ReadLine());
				}
			}
			Console.WriteLine("---Конец заполнения матрицы---");
			return matrix;
		}

		static void PrintMatrix(int[,] matrix, string name)
		{
			Console.WriteLine("### Матрица {0}: ###", name);
			for (int row = 0; row < matrix.GetLength(0); row++)
			{
				for (int column = 0; column < matrix.GetLength(1); column++)
				{
					Console.Write(Convert.ToString(matrix[row, column]) + " ");
				}
				Console.WriteLine();
			}
			Console.WriteLine();
		}

		static void Task2()
		{
			Console.WriteLine("Задание 2 - \"Перевод из двоичной системы счисления в десятичную\"");
			Console.WriteLine("Текст задания:Привести число в  десятичной системе счисления в двоичную систему счисления.\nВывести оба значения на экран.\nПоменять местами первую и третью триады.\nПеревести новое число в десятичную систему счисления.\nНа экран вывести новое число в двоичной и десятичной системах счисления.");
			Console.WriteLine("\nВведите исходное число:");
			int input = Convert.ToInt32(Console.ReadLine());
			int[] binaryInput = DecimalToBinary(input);

			if (binaryInput.Length < 9)
			{
				Console.WriteLine("В двочиной записи исходного числа меньше трёх триад.\nЭтого не хаватает для операции по смене триад.\nДобавить незначащие нули?\n1 - Да\n2 - Пропустить операцию по смене триад");
				int option = GetOption(1, 2);
				switch (option)
				{
					case 1:
						Console.WriteLine("Будут добавлены незначащие нули.");
						binaryInput = AddTrailingZeroes(binaryInput);
						break;
					case 2:
						Console.WriteLine("Операция смены триад не будет выполнена.");
						break;
				}
			}

			Console.WriteLine("\nИсходное число:");
			Console.WriteLine(input);
			Console.WriteLine("Исходное число в двоичной:");
			PrintBinary(binaryInput);
			Console.WriteLine();

			if (binaryInput.Length >= 9)
			{
				int[] firstTriad = new int[3];
				for (int index = 0; index < 3; index++)
				{
					firstTriad[index] = binaryInput[index];
				}

				int[] thirdTriad = new int[3];
				for (int index = 0; index < 3; index++)
				{
					thirdTriad[index] = binaryInput[index + 6];
				}

				Console.WriteLine("Первая триада:");
				PrintBinary(firstTriad);
				Console.WriteLine("Третья триада:");
				PrintBinary(thirdTriad);
				Console.WriteLine();

				int[] swapped = new int[binaryInput.Length];
				Array.Copy(binaryInput, swapped, binaryInput.Length);
				for (int index = 0; index < 3; index++)
				{
					swapped[index + 6] = firstTriad[index]; // Первую триаду на место третьей
				}
				for (int index = 0; index < 3; index++)
				{
					swapped[index] = thirdTriad[index]; // Третью триаду на место первой
				}
				Console.WriteLine("Получившееся число в десятичной:");
				Console.WriteLine(BinaryToDecimal(swapped));
				Console.WriteLine("Получившееся число в двочиной:");
				PrintBinary(swapped);
			}
		}

		static int[] DecimalToBinary(int input)
		{
			int bitLength;
			if (input > 0)
			{
				bitLength = Convert.ToInt32(Math.Ceiling(Math.Log2(input) + 0.00001)); // Calculating how many bits will the number take
			}
			else
			{
				bitLength = 1;
			}
			int[] result = new int[bitLength];
			int index = 0;
			while (input > 0)
			{
				result[index] = input % 2;
				//Console.WriteLine(input % 2);
				input /= 2;
				index++;
			}
			return result;
		}

		static int[] AddTrailingZeroes(int[] inputArray)
		{
			int[] result = new int[9];
			for (int i = 0; i < inputArray.Length; i++)
			{
				result[i] = inputArray[i];
			}
			for (int i = result.Length; i < 9; i++)
			{
				result[i] = 0;
			}
			return result;
		}

		static int BinaryToDecimal(int[] inputArray)
		{
			int result = 0;
			for (int power = 0; power < inputArray.Length; power++)
			{
				result += Convert.ToInt32(Math.Pow(2, power) * inputArray[power]);
			}
			return result;
		}

		static void PrintBinary(int[] input)
		{
			for (int i = input.Length - 1; i >= 0; i--)
			{
				Console.Write(input[i]);
			}
			Console.WriteLine();
		}
	}
}
