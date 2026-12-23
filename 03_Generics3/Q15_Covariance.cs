namespace GenericsAssignment
{
    public interface IProducer<out T>
    {
        T Get();
    }

    public class DogProducer : IProducer<Dog>
    {
        public Dog Get()
        {
            return new Dog();
        }
    }
}
