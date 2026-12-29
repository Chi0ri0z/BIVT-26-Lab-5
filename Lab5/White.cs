using System.Linq;
using System.Runtime.InteropServices;

namespace Lab5
{
    public class White
    {
        public double Task1(int[,] matrix)
        {
            double average = 0;

            // code here
            int count = 0;
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    if (matrix[i, j] > 0)
                    {
                        average += matrix[i, j];
                        count++; 
                    }
                }
            }
            if (count == 0) return 0;
            average /= count;
            // end

            return average;
        }
        public (int row, int col) Task2(int[,] matrix)
        {
            int row = 0, col = 0;

            // code here
            if (matrix != null && matrix.GetLength(0) > 0 && matrix.GetLength(1) > 0)
            {
                int minVal = matrix[0, 0];
                for (int i = 0; i < matrix.GetLength(0); i++)
                {
                    for (int j = 0; j < matrix.GetLength(1); j++)
                    {
                        if (matrix[i, j] < minVal)
                        {
                            minVal = matrix[i, j];
                            row = i;
                            col = j;
                        }
                    }
                }
            }
            // end

            return (row, col);
        }
        public void Task3(int[,] matrix, int k)
        {

            // code here
            if (matrix == null || k < 0 || k >= matrix.GetLength(1) || matrix.GetLength(0) == 0)
            {
                return;
            }
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            int maxRowIndex = 0;
            for (int i = 1; i < rows; i++)
            {
                if (matrix[i, k] > matrix[maxRowIndex, k])
                {
                    maxRowIndex = i;
                }
            }
            if (maxRowIndex != 0)
            {
                for (int j = 0; j < cols; j++)
                {
                    int temp = matrix[0, j];
                    matrix[0, j] = matrix[maxRowIndex, j];
                    matrix[maxRowIndex, j] = temp;
                }
            }
            // end

        }
        public int[,] Task4(int[,] matrix)
        {
            int[,] answer = null;

            // code here
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            if (rows <= 1)
            {
                answer = new int[0, cols];
            }
            else
            {
                int minRowIndex = 0;
                for (int i = 1; i < rows; i++)
                { 
                    if (matrix[i, 0] < matrix[minRowIndex, 0])
                    {
                        minRowIndex = i;
                    }
                }
                answer = new int[rows - 1, cols];
                int newRow = 0;
                for (int i = 0; i < rows; i++)
                {
                    if (i == minRowIndex)
                    {
                        continue; 
                    }
                    for (int j = 0; j < cols; j++)
                    {
                        answer[newRow, j] = matrix[i, j];
                    }
                    newRow++; 
                }
            }
            // end

            return answer;
        }
        public int Task5(int[,] matrix)
        {
            int sum = 0;

            // code here
            if (matrix == null || matrix.GetLength(0) != matrix.GetLength(1))
            {
                return 0;
            }
            int n = matrix.GetLength(0);
            for (int i = 0; i < n; i++)
            {
                sum += matrix[i, i];
            }
            // end

            return sum;
        }
        public void Task6(int[,] matrix)
        {

            // code here
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            for (int i = 0; i < rows; i++)
            {
                int firstNegIndex = -1; 
                int lastNegIndex = -1;
                for (int j = 0; j < cols; j++)
                {
                    if (matrix[i, j] < 0)
                    {
                        if (firstNegIndex == -1)
                        {
                            firstNegIndex = j;
                        }
                        lastNegIndex = j;
                    }
                }
                if (firstNegIndex <= 0)
                {
                    continue;
                }
                int maxIndex = 0;
                for (int j = 1; j < firstNegIndex; j++)
                {
                    if (matrix[i, j] > matrix[i, maxIndex])
                    {
                        maxIndex = j;
                    }
                }
                int temp = matrix[i, maxIndex];
                matrix[i, maxIndex] = matrix[i, lastNegIndex];
                matrix[i, lastNegIndex] = temp;
            }
            // end

        }
        public int[] Task7(int[,] matrix)
        {
            int[] negatives = null;

            // code here
            if (matrix != null)
            {
                int count = 0;
                foreach (int num in matrix)
                {
                    if (num < 0)
                    {
                        count++;
                    }
                }
                if (count > 0)
                {
                    negatives = new int[count];
                    int index = 0;
                    for (int i = 0; i < matrix.GetLength(0); i++)
                    {
                        for (int j = 0; j < matrix.GetLength(1); j++)
                        {
                            if (matrix[i, j] < 0)
                            {
                                negatives[index] = matrix[i, j];
                                index++;
                            }
                        }
                    }
                }
            }
            // end

            return negatives;
        }
        public void Task8(int[,] matrix)
        {

            // code here
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            if (cols <= 1)
            {
                return;
            }
            for (int i = 0; i < rows; i++)
            {
                int maxCol = 0;
                for (int j = 1; j < cols; j++)
                {
                    if (matrix[i, j] > matrix[i, maxCol])
                    {
                        maxCol = j;
                    }
                }
                if (maxCol == 0)
                {
                    matrix[i, 1] *= 2;
                }
                else if (maxCol == cols - 1)
                {
                    matrix[i, cols - 2] *= 2;
                }
                else
                {
                    if (matrix[i, maxCol - 1] <= matrix[i, maxCol + 1])
                    {
                        matrix[i, maxCol - 1] *= 2;
                    }
                    else
                    {
                        matrix[i, maxCol + 1] *= 2;
                    }
                }
            }
            // end

        }
        public void Task9(int[,] matrix)
        {

            // code here
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols / 2; j++)
                {
                    int oppositeCol = cols - 1 - j;
                    int temp = matrix[i, j];
                    matrix[i, j] = matrix[i, oppositeCol];
                    matrix[i, oppositeCol] = temp;
                }
            }
            // end

        }
        public void Task10(int[,] matrix)
        {

            // code here
            if (matrix == null || matrix.GetLength(0) != matrix.GetLength(1))
            {
                return;
            }
            int n = matrix.GetLength(0);
            for (int i = n / 2; i < n; i++)
            {
                for (int j = 0; j <= i; j++)
                {
                    matrix[i, j] = 1;
                }
            }
            // end

        }
        public int[,] Task11(int[,] matrix)
        {
            int[,] answer = null;

            // code here
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            bool[] hasZero = new bool[rows];
            int validRowsCount = 0;
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    if (matrix[i, j] == 0)
                    {
                        hasZero[i] = true;
                        break; 
                    }
                }
                if (!hasZero[i])
                {
                    validRowsCount++; 
                }
            }
            answer = new int[validRowsCount, cols];
            int newRow = 0;
            for (int i = 0; i < rows; i++)
            {
                if (hasZero[i])
                {
                    continue;
                }
                for (int j = 0; j < cols; j++)
                {
                    answer[newRow, j] = matrix[i, j];
                }
                newRow++;
            }
            // end

            return answer;
        }
        public void Task12(int[][] array)
        {

            // code here
            int n = array.Length;
            if (n <= 1)
            {
                return;
            }
            int[] sums = new int[n];
            for (int i = 0; i < n; i++)
            {
                int currentSum = 0;
                for (int j = 0; j < array[i].Length; j++)
                {
                    currentSum += array[i][j];
                }
                sums[i] = currentSum;
            }
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - 1 - i; j++)
                {
                    if (sums[j] > sums[j + 1])
                    {
                        int tempSum = sums[j];
                        sums[j] = sums[j + 1];
                        sums[j + 1] = tempSum;
                        int[] tempRow = array[j];
                        array[j] = array[j + 1];
                        array[j + 1] = tempRow; 
                    }
                }
            }
            // end

        }
    }
}