using System;

namespace AnimalInheritanceDemo
{
    // Base class Animal - This is the parent class that other classes will inherit from
    class Animal
    {
        // Virtual method that can be overridden by derived classes
        // The 'virtual' keyword allows derived classes to provide their own implementation
        public virtual void MakeSound()
        {
            Console.WriteLine("Some generic sound");
        }
    }

    // Derived class Dog - Inherits from Animal class using the colon (:) syntax
    class Dog : Animal
    {
        // Override the MakeSound method from the base Animal class
        // The 'override' keyword indicates we're replacing the base class implementation
        public override void MakeSound()
        {
            Console.WriteLine("Bark");
        }
    }

    // Derived class Cat - Also inherits from Animal class
    class Cat : Animal
    {
        // Override the MakeSound method with Cat-specific behavior
        public override void MakeSound()
        {
            Console.WriteLine("Meow");
        }
    }

    // Main program class
    class Program
    {
        // Entry point of the application
        static void Main(string[] args)
        {
            Console.WriteLine("=== Animal Inheritance and Method Overriding Demo ===\n");

            // Create an instance of the base Animal class
            Animal genericAnimal = new Animal();
            Console.Write("Generic Animal: ");
            genericAnimal.MakeSound(); // Calls the base class method

            // Create an instance of the Dog class
            Dog myDog = new Dog();
            Console.Write("Dog: ");
            myDog.MakeSound(); // Calls the overridden method in Dog class

            // Create an instance of the Cat class
            Cat myCat = new Cat();
            Console.Write("Cat: ");
            myCat.MakeSound(); // Calls the overridden method in Cat class

            Console.WriteLine("\n=== Demonstrating Polymorphism ===");

            // Polymorphism: Using base class reference to hold derived class objects
            // This shows that the correct overridden method is called at runtime
            Animal[] animals = { new Animal(), new Dog(), new Cat() };

            for (int i = 0; i < animals.Length; i++)
            {
                Console.Write($"Animal {i + 1}: ");
                animals[i].MakeSound(); // Runtime determines which method to call
            }

            // Keep console window open
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}