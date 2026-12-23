namespace GenericsAssignment
{
    public class Defaults
    {
        public static T GetDefault<T>()
        {
            return default(T);
        }
    }
}
