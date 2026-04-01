using System;

namespace StaticFactory
{
    public interface IAnimal
    {
        void Speak();
    }

    public class Dog : IAnimal
    {
        public void Speak()
        {
            Console.WriteLine("woof");
        }
    }

    public class Cat : IAnimal
    {
        public void Speak()
        {
            Console.WriteLine("meow");
        }
    }

    public static class AnimalFactory
    {
        public static IAnimal Create(string animalType)
        {
            return animal.ToLower() switch
            {
                "dog" => new Dog(),
                "cat" => new Cat(),
                _ => throw new ArgumentException($"Unknown animal type: '{animal}'")
            };
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            IAnimal dog = AnimalFactory.Create("dog");
            IAnimal cat = AnimalFactory.Create("cat");

            dog.Speak(); // "woof"
            cat.Speak(); // "meow"
        }
    }
}