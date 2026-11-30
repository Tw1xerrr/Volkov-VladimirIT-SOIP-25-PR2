using System;
using System.Collections.Generic;

abstract class Vehicle
{
    protected string brand;
    protected string model;
    protected int year;

    public Vehicle(string brand, string model, int year)
    {
        this.brand = brand;
        this.model = model;
        this.year = year;
    }

    public string Brand
    {
        get { return brand; }
        set { brand = value; }
    }

    public string Model
    {
        get { return model; }
        set { model = value; }
    }

    public int Year
    {
        get { return year; }
        set { year = value; }
    }

    public abstract void StartEngine();

    public virtual string GetInfo()
    {
        return brand + " " + model + ", год: " + year;
    }
}

class Car : Vehicle
{
    private int numberOfDoors;

    public Car(string brand, string model, int year, int numberOfDoors)
        : base(brand, model, year)
    {
        this.numberOfDoors = numberOfDoors;
    }

    public int NumberOfDoors
    {
        get { return numberOfDoors; }
        set { numberOfDoors = value; }
    }

    public override void StartEngine()
    {
        Console.WriteLine("Машина " + brand + " " + model + " завелась.");
    }

    public override string GetInfo()
    {
        return base.GetInfo() + ", дверей: " + numberOfDoors;
    }
}

class Motorcycle : Vehicle
{
    private bool hasSidecar;

    public Motorcycle(string brand, string model, int year, bool hasSidecar)
        : base(brand, model, year)
    {
        this.hasSidecar = hasSidecar;
    }

    public bool HasSidecar
    {
        get { return hasSidecar; }
        set { hasSidecar = value; }
    }

    public override void StartEngine()
    {
        Console.WriteLine("Мотоцикл " + brand + " " + model + " завелся.");
    }

    public override string GetInfo()
    {
        return base.GetInfo() + ", коляска: " + (hasSidecar ? "есть" : "нет");
    }
}

class Program
{
    static int ReadYear()
    {
        int year;
        Console.Write("Год выпуска: ");

        while (!int.TryParse(Console.ReadLine(), out year))
        {
            Console.Write("Введите год цифрами: ");
        }

        return year;
    }

    static void Main()
    {
        List<Vehicle> vehicles = new List<Vehicle>();

        while (true)
        {
            Console.WriteLine("\n1 - Добавить машину");
            Console.WriteLine("2 - Добавить мотоцикл");
            Console.WriteLine("3 - Показать список");
            Console.WriteLine("4 - Завести транспорт");
            Console.WriteLine("5 - Выход");
            Console.Write("Выбор: ");

            int choice;
            if (!int.TryParse(Console.ReadLine(), out choice))
            {
                Console.WriteLine("Нужно ввести число.");
                continue;
            }

            if (choice == 1)
            {
                Console.Write("Марка: ");
                string brand = Console.ReadLine();

                Console.Write("Модель: ");
                string model = Console.ReadLine();

                int year = ReadYear();

                int doors;
                Console.Write("Количество дверей: ");
                while (!int.TryParse(Console.ReadLine(), out doors))
                {
                    Console.Write("Введите количество дверей цифрами: ");
                }

                vehicles.Add(new Car(brand, model, year, doors));
                Console.WriteLine("Машина добавлена.");
            }
            else if (choice == 2)
            {
                Console.Write("Марка: ");
                string brand = Console.ReadLine();

                Console.Write("Модель: ");
                string model = Console.ReadLine();

                int year = ReadYear();

                Console.Write("Есть коляска (да/нет): ");
                bool sidecar = Console.ReadLine().ToLower() == "да";

                vehicles.Add(new Motorcycle(brand, model, year, sidecar));
                Console.WriteLine("Мотоцикл добавлен.");
            }
            else if (choice == 3)
            {
                if (vehicles.Count == 0)
                {
                    Console.WriteLine("Список пуст.");
                }
                else
                {
                    foreach (Vehicle v in vehicles)
                    {
                        Console.WriteLine(v.GetInfo());
                    }
                }
            }
            else if (choice == 4)
            {
                if (vehicles.Count == 0)
                {
                    Console.WriteLine("Список пуст.");
                }
                else
                {
                    foreach (Vehicle v in vehicles)
                    {
                        v.StartEngine();
                    }
                }
            }
            else if (choice == 5)
            {
                break;
            }
            else
            {
                Console.WriteLine("Такого пункта нет.");
            }
        }
    }
}
