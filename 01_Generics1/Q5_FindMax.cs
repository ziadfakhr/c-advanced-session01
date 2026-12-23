namespace GenericsAssignment
{
    public class FindMaxHelper
    {
        public static T FindMax<T>(T a, T b)
        {
            int max = numbers[0];

            for (int i = 1; i < numbers.Length; i++)
            {
                if (numbers[i] > max)
                {
                    max = numbers[i];
                }
            }

            return max;
        }
    }
}
