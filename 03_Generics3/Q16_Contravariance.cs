namespace GenericsAssignment
{
    public interface IConsumer<in T>
    {
        void Consume(T item);
    }

    public class AnimalConsumer : IConsumer<Animal>
    {
        public void Consume(Animal item)
        {
            System.Console.WriteLine("Animal received");
        }
    }
}
