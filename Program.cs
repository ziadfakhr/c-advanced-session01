using GenericsAssignment;
using System;
using System.Data;

namespace GenericsAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
            // Q1:What is a generic class? Why use generics?
            // A generic class is a class that can work with different data types.
            // We use generics to reuse code and keep type safety.

            //###############################################################

            // Q2: Container
            Console.WriteLine("Q2 - Container");
            Container<int> container = new Container<int>();
            container.Add(10);
            container.Add(20);
            Console.WriteLine(container.Get(0));

            // Q3: Pair

            //Multiple type parameters means a generic class or method uses more than one type placeholder, such as TKey and TValue
            Console.WriteLine("\nQ3 - Pair");
            Pair<int, string> pair = new Pair<int, string>(1, "Ahmed");
            Console.WriteLine(pair.Key);
            Console.WriteLine(pair.Value);

            // Q4: Swap

            // A generic method is a method that uses a type parameter, so it can work with different data types.


            Console.WriteLine("\nQ4 - Swap");
            int x = 10, y = 20;
            Swap.Swap(ref x, ref y);
            Console.WriteLine("x = " + x);
            Console.WriteLine("y = " + y);

            // Q5: FindMax

            //A generic interface is an interface that uses a type parameter, so it can work with different data types
            Console.WriteLine("\nQ5 - FindMax");
            Console.WriteLine(FindMaxHelper.FindMax(10, 20));

            // Q6 created (IRepository)


            // Q7: struct constraint
            // The struct constraint in C# Generics means that the generic type must be a Value Type
            Console.WriteLine("\nQ7 - Struct constraint");
            ConstraintExamples.PrintValue(100);

            // Q8: class constraint
            // The class constraint in C# Generics means that the generic type must be a Reference Type
            Console.WriteLine("\nQ8 - Class constraint");
            ConstraintExamples.PrintClass("Hello");

            // Q9: new() constraint
            //The new() constraint in C# Generics means that the generic type must have a public parameterless constructor
            Console.WriteLine("\nQ9 - New constraint");
            Dog createdDog = ConstraintExamples.CreateObject<Dog>();
            createdDog.Eat();

            // Q10: interface constraint
           // The Interface Constraint in C# Generics means that the generic type T must implement a specific interface
            Console.WriteLine("\nQ10 - Interface constraint");
            ConstraintExamples.Compare(10, 20);

            // Q11: base class constraint
            //The Base Class Constraint in C# Generics means that the generic type T must inherit from a specific class
            Console.WriteLine("\nQ11 - Base class constraint");
            Animal animal = new Animal();
            ConstraintExamples.ShowAnimal(animal);

            // Q12: multiple constraints
            Console.WriteLine("\nQ12 - Multiple constraints");
            Dog dog = ConstraintExamples.CreateAnimal<Dog>();
            dog.Eat();

            // Q13: default keyword
            //
            Console.WriteLine("\nQ13 - Default keyword");
            Console.WriteLine(Defaults.GetDefault<int>());
            Console.WriteLine(Defaults.GetDefault<bool>());

            // Q14: SafeList
            Console.WriteLine("\nQ14 - SafeList");
            SafeList<int> safeList = new SafeList<int>();
            safeList.Add(10);
            safeList.Add(20);
            Console.WriteLine(safeList.Get(0));
            Console.WriteLine(safeList.Get(5));

            // Q15: Covariance
            Console.WriteLine("\nQ15 - Covariance");
            IProducer<Animal> producer = new DogProducer();
            Animal producedAnimal = producer.Get();
            producedAnimal.Eat();

            // Q16: Contravariance
            Console.WriteLine("\nQ16 - Contravariance");
            IConsumer<Dog> consumer = new AnimalConsumer();
            consumer.Consume(new Dog());

            // Q18: Static members
            Console.WriteLine("\nQ18 - Static members");
            Counter<int> c1 = new Counter<int>();
            Counter<int> c2 = new Counter<int>();
            Counter<string> c3 = new Counter<string>();
            Console.WriteLine("int count = " + Counter<int>.Count);
            Console.WriteLine("string count = " + Counter<string>.Count);

            // Q19: Inheritance
            Console.WriteLine("\nQ19 - Generic inheritance");
            StringBox box = new StringBox();
            box.Value = "Hello";
            box.Show();

            // Q20: Cache
            Console.WriteLine("\nQ20 - Cache");
            Cache<int, string> cache = new Cache<int, string>();
            cache.Add(1, "Ahmed", 60);
            Console.WriteLine(cache.Get(1));
            Console.WriteLine(cache.Contains(1));
            cache.Remove(1);
            Console.WriteLine(cache.Contains(1));

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
