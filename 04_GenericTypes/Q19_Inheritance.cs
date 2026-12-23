namespace GenericsAssignment
{
    public class Box<T>
    {
        public T Value;

        public void Show()
        {
            System.Console.WriteLine(Value);
        }
    }

    public class StringBox : Box<string>
    {
    }
}
