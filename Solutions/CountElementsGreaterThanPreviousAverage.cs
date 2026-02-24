namespace HackerRank.Solutions;

public static class CountElementsGreaterThanPreviousAverage
{
    public static void Run()
    {
        Console.WriteLine("Ejecutando - Count Elements Greater Than Previous Average");

        int responseTimesCount = Convert.ToInt32(Console.ReadLine().Trim());

        List<int> responseTimes = new List<int>();

        for (int i = 0; i < responseTimesCount; i++)
        {
            int responseTimesItem = Convert.ToInt32(Console.ReadLine().Trim());
            responseTimes.Add(responseTimesItem);
        }

        int result = Result.countResponseTimeRegressions(responseTimes);

        Console.WriteLine(result);
    }

    class Result
    {

        /*
         * Complete the 'countResponseTimeRegressions' function below.
         *
         * The function is expected to return an INTEGER.
         * The function accepts INTEGER_ARRAY responseTimes as parameter.
         */

        public static int countResponseTimeRegressions(List<int> responseTimes)
        {
            if (responseTimes.Count < 2)
            {
                return 0;
            }

            int sum = responseTimes[0];
            int count = 0;
            for (int i = 1; i < responseTimes.Count; i++)
            {
                var average = sum / i;
                if (responseTimes[i] > average)
                {
                    count++;
                }

                sum += responseTimes[i];
            }

            return count;
        }
    }
}
