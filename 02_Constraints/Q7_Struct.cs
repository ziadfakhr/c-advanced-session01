using System;

namespace GenericsAssignment
{
    public class ConstraintExamples
    {
        public static void PrintValue<T>(T value) where T : struct
        {
            Console.WriteLine(value);
        }

        // Q8
        public static void PrintClass<T>(T value) where T : class
        {
            Console.WriteLine(value);
        }

        // Q9
        public static T CreateObject<T>() where T : new()
        {
            return new T();
        }

        // Q10
        public static void Compare<T>(T a, T b) where T : IComparable<T>
        {
            Console.WriteLine(a.CompareTo(b));
        }

        // Q11
        public static void ShowAnimal<T>(T animal) where T : Animal
        {
            animal.Eat();
        }

        // Q12
        public static T CreateAnimal<T>()
            where T : Animal, IComparable<T>, new()
        {
            return new T();
        }
    }
}
