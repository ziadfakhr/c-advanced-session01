namespace GenericsAssignment
{
    public class Dog : Animal, IComparable<Dog>
    {
        public Dog()
        {
        }

        public int CompareTo(Dog other)
        {
            return 0;
        }
    }
}
