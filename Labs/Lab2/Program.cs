namespace Lab2
{
    internal class Program
    {
        static void Main()
        {
            int[][] grades =
            {
                new int[] { 75, 80, 92, 88, 65, 78, 90, 85, 72, 95 },
                new int[] { 60, 74, 68, 82, 77, 70, 85, 66, 73, 79, 80 },
                new int[] { 91, 84, 96, 87, 100, 89, 93, 82, 90, 94, 86, 88 }
            };

            int totalSum = 0;
            int totalCount = 0;
            int overallMin = grades[0][0];
            int overallMax = grades[0][0];

            for (int i = 0; i < grades.Length; i++)
            {
                int[] group = grades[i];
                int sum = 0;
                int min = group[0];
                int max = group[0];

                foreach (int grade in group)
                {
                    sum += grade;
                    min = Math.Min(min, grade);
                    max = Math.Max(max, grade);
                }

                PrintStatistics($"Group {i + 1}", sum, group.Length, min, max);

                totalSum += sum;
                totalCount += group.Length;
                overallMin = Math.Min(overallMin, min);
                overallMax = Math.Max(overallMax, max);
            }

            PrintStatistics("All students", totalSum, totalCount, overallMin, overallMax);
        }

        static void PrintStatistics(string label, int sum, int count, int min, int max)
        {
            double average = (double)sum / count;
            Console.WriteLine($"{label}: average = {average:F2}, min = {min}, max = {max}");
        }
    }
}
