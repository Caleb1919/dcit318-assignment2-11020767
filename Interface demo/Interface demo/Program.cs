using System;

namespace InterfaceDemo
{
    // Interface definition - Defines a contract that implementing classes must follow
    // Interfaces use 'I' prefix by convention (IMovable, IComparable, etc.)
    // All members in an interface are implicitly public and abstract
    interface IMovable
    {
        // Interface method - no implementation, just the signature
        // Classes that implement this interface MUST provide an implementation
        void Move();

        // Interfaces can also have properties (C# feature)
        // Let's add a property to make the example more comprehensive
        int Speed { get; set; }
    }

    // Additional interface to demonstrate multiple interface implementation
    interface IStartable
    {
        void Start();
        void Stop();
    }

    // Car class implements the IMovable interface
    // Classes can implement multiple interfaces using comma separation
    class Car : IMovable, IStartable
    {
        // Private field to store speed
        private int speed;
        private bool isRunning;

        // Constructor
        public Car()
        {
            speed = 0;
            isRunning = false;
        }

        // Implement the Speed property from IMovable interface
        // This MUST be implemented since it's part of the interface contract
        public int Speed
        {
            get { return speed; }
            set { speed = value >= 0 ? value : 0; } // Ensure non-negative speed
        }

        // Implement the Move method from IMovable interface
        // This MUST be implemented since it's part of the interface contract
        public void Move()
        {
            if (isRunning)
            {
                Console.WriteLine($"Car is moving at {Speed} km/h");
            }
            else
            {
                Console.WriteLine("Car cannot move - engine is not started!");
            }
        }

        // Implement Start method from IStartable interface
        public void Start()
        {
            isRunning = true;
            Console.WriteLine("Car engine started");
        }

        // Implement Stop method from IStartable interface
        public void Stop()
        {
            isRunning = false;
            Speed = 0;
            Console.WriteLine("Car engine stopped");
        }

        // Additional Car-specific method (not from interface)
        public void Honk()
        {
            Console.WriteLine("Beep beep!");
        }
    }

    // Bicycle class also implements the IMovable interface
    class Bicycle : IMovable
    {
        private int speed;
        private string riderName;

        // Constructor with optional rider name
        public Bicycle(string riderName = "Anonymous")
        {
            this.riderName = riderName;
            speed = 0;
        }

        // Implement the Speed property from IMovable interface
        public int Speed
        {
            get { return speed; }
            set { speed = value >= 0 ? value : 0; }
        }

        // Implement the Move method from IMovable interface
        // Different implementation than Car - this shows interface flexibility
        public void Move()
        {
            Console.WriteLine($"Bicycle is moving at {Speed} km/h (rider: {riderName})");
        }

        // Additional Bicycle-specific method
        public void RingBell()
        {
            Console.WriteLine("Ring ring!");
        }

        // Property to access rider name
        public string RiderName
        {
            get { return riderName; }
            set { riderName = value; }
        }
    }

    // Airplane class - Another example of IMovable implementation
    class Airplane : IMovable, IStartable
    {
        private int speed;
        private bool enginesStarted;
        private int altitude;

        public Airplane()
        {
            speed = 0;
            enginesStarted = false;
            altitude = 0;
        }

        public int Speed
        {
            get { return speed; }
            set { speed = value >= 0 ? value : 0; }
        }

        public void Move()
        {
            if (enginesStarted)
            {
                Console.WriteLine($"Airplane is flying at {Speed} km/h at altitude {altitude} meters");
            }
            else
            {
                Console.WriteLine("Airplane cannot move - engines not started!");
            }
        }

        public void Start()
        {
            enginesStarted = true;
            Console.WriteLine("Airplane engines started");
        }

        public void Stop()
        {
            enginesStarted = false;
            speed = 0;
            altitude = 0;
            Console.WriteLine("Airplane engines stopped");
        }

        public void TakeOff()
        {
            if (enginesStarted && speed > 200)
            {
                altitude = 10000;
                Console.WriteLine("Airplane has taken off!");
            }
        }
    }

    // Main program class
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Interface Implementation Demo ===\n");

            // Create instances of classes that implement IMovable
            Car myCar = new Car();
            Bicycle myBike = new Bicycle("John");
            Airplane myPlane = new Airplane();

            Console.WriteLine("=== Basic Movement Examples ===");

            // Set speeds and try to move
            myCar.Speed = 60;
            myBike.Speed = 25;
            myPlane.Speed = 500;

            // These calls demonstrate interface implementation
            myCar.Move();   // Won't move because engine not started
            myBike.Move();  // Will move immediately
            myPlane.Move(); // Won't move because engines not started

            Console.WriteLine("\n=== Starting Engines ===");

            // Start the vehicles that need it
            myCar.Start();
            myPlane.Start();

            // Now try moving again
            myCar.Move();
            myPlane.Move();

            Console.WriteLine("\n=== Vehicle-Specific Actions ===");

            // Call vehicle-specific methods
            myCar.Honk();
            myBike.RingBell();
            myPlane.TakeOff();

            Console.WriteLine("\n=== Polymorphism with Interfaces ===");

            // Interface polymorphism - using interface reference to hold different objects
            // This is the power of interfaces - common behavior across different classes
            IMovable[] movableObjects = { myCar, myBike, myPlane };

            Console.WriteLine("All movable objects:");
            for (int i = 0; i < movableObjects.Length; i++)
            {
                Console.Write($"Object {i + 1} ({movableObjects[i].GetType().Name}): ");
                movableObjects[i].Move(); // Calls the appropriate implementation
            }

            Console.WriteLine("\n=== Interface Reference Example ===");

            // Using interface reference to access only interface members
            IMovable genericMovable = new Car();
            genericMovable.Speed = 80;
            genericMovable.Move(); // Only interface methods available through this reference

            // Note: We cannot call car.Honk() through IMovable reference
            // genericMovable.Honk(); // This would cause compilation error

            // But we can cast back to access specific methods
            if (genericMovable is Car specificCar)
            {
                ((IStartable)specificCar).Start(); // Cast to IStartable to access Start
                specificCar.Move(); // Now it will work
                specificCar.Honk(); // Car-specific method
            }

            Console.WriteLine("\n=== Multiple Interface Implementation ===");

            // Demonstrate that classes can implement multiple interfaces
            Car anotherCar = new Car();

            // Use as IMovable
            IMovable movable = anotherCar;
            movable.Speed = 100;

            // Use as IStartable
            IStartable startable = anotherCar;
            startable.Start();

            // Now move
            movable.Move();

            // Keep console window open
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}