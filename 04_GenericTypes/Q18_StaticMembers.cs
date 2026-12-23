namespace GenericsAssignment
{
    public class Counter<T>
    {
        public static int Count = 0;

        public Counter()
        {
            Count++;
        }
    }
}
