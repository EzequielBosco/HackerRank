namespace HackerRank.Solutions;

public static class FindTheSmallestMissingPositiveInteger
{
    public static void Run()
    {
        Console.WriteLine("Ejecutando - Find The Smallest Missing Positive Integer");

        int orderNumbersCount = Convert.ToInt32(Console.ReadLine().Trim());

        List<int> orderNumbers = new List<int>();

        for (int i = 0; i < orderNumbersCount; i++)
        {
            int orderNumbersItem = Convert.ToInt32(Console.ReadLine().Trim());
            orderNumbers.Add(orderNumbersItem);
        }

        int result = Result.findSmallestMissingPositive(orderNumbers);

        Console.WriteLine(result);
    }

    class Result
    {

        /*
         * Complete the 'findSmallestMissingPositive' function below.
         *
         * The function is expected to return an INTEGER.
         * The function accepts INTEGER_ARRAY orderNumbers as parameter.
         */

        public static int findSmallestMissingPositive(List<int> orderNumbers)
        {
            int n = orderNumbers.Count;

            // Reubico cada número en su posición correcta si es válido
            for (int i = 0; i < n; i++)
            {
                while (orderNumbers[i] > 0 &&
                       orderNumbers[i] <= n &&
                       orderNumbers[i] != orderNumbers[orderNumbers[i] - 1])
                {
                    int correctIndex = orderNumbers[i] - 1;

                    int temp = orderNumbers[i];
                    orderNumbers[i] = orderNumbers[correctIndex];
                    orderNumbers[correctIndex] = temp;
                }
            }

            // Busco el primer índice incorrecto
            for (int i = 0; i < n; i++)
            {
                if (orderNumbers[i] != i + 1)
                {
                    return i + 1;
                }
            }

            // Si todos están en su lugar, falta el siguiente
            return n + 1;
        }
    }
}
