using System;
using System.Collections.Generic;
using System.Linq;

class Firm
{
    public string Name { get; set; }
    public DateTime FoundationDate { get; set; }
    public string BusinessProfile { get; set; } 
    public string DirectorFullName { get; set; }
    public int EmployeeCount { get; set; }
    public string Address { get; set; }

    public void Print()
    {
        Console.WriteLine($"{Name}, {BusinessProfile}, Директор: {DirectorFullName}, Співробітників: {EmployeeCount}, Адреса: {Address}, Заснована: {FoundationDate.ToShortDateString()}");
    }
}

class Phone
{
    public string Name { get; set; }
    public string Manufacturer { get; set; }
    public decimal Price { get; set; }
    public DateTime ReleaseDate { get; set; }

    public void Print()
    {
        Console.WriteLine($"{Name}, {Manufacturer}, Ціна: {Price}, Дата випуску: {ReleaseDate.ToShortDateString()}");
    }
}

class Program
{
    static void Main()
    {
        List<Firm> firms = new List<Firm>
        {
            new Firm { Name="Foodies", BusinessProfile="Food", DirectorFullName="John White", EmployeeCount=120, Address="London", FoundationDate=DateTime.Now.AddYears(-3)},
            new Firm { Name="Tech Solutions", BusinessProfile="IT", DirectorFullName="Alice Black", EmployeeCount=250, Address="New York", FoundationDate=DateTime.Now.AddYears(-1)},
            new Firm { Name="MarketPro", BusinessProfile="Marketing", DirectorFullName="Bob Green", EmployeeCount=80, Address="London", FoundationDate=DateTime.Now.AddYears(-5)},
            new Firm { Name="White Food Ltd", BusinessProfile="Food", DirectorFullName="Sarah Black", EmployeeCount=150, Address="London", FoundationDate=DateTime.Now.AddDays(-123)},
            new Firm { Name="IT & Marketing", BusinessProfile="IT", DirectorFullName="James White", EmployeeCount=180, Address="Paris", FoundationDate=DateTime.Now.AddYears(-2)}
        };

        Console.WriteLine("Всі фірми:");
        firms.ForEach(f => f.Print());

        Console.WriteLine("\nФірми з 'Food' в назві:");
        firms.Where(f => f.Name.Contains("Food")).ToList().ForEach(f => f.Print());

        Console.WriteLine("\nФірми в галузі маркетингу:");
        firms.Where(f => f.BusinessProfile == "Marketing").ToList().ForEach(f => f.Print());

        Console.WriteLine("\nФірми в галузі маркетингу або IT:");
        firms.Where(f => f.BusinessProfile == "Marketing" || f.BusinessProfile == "IT").ToList().ForEach(f => f.Print());

        Console.WriteLine("\nФірми з кількістю співробітників > 100:");
        firms.Where(f => f.EmployeeCount > 100).ToList().ForEach(f => f.Print());

        Console.WriteLine("\nФірми з кількістю співробітників від 100 до 300:");
        firms.Where(f => f.EmployeeCount >= 100 && f.EmployeeCount <= 300).ToList().ForEach(f => f.Print());

        Console.WriteLine("\nФірми в Лондоні:");
        firms.Where(f => f.Address == "London").ToList().ForEach(f => f.Print());

        Console.WriteLine("\nФірми з прізвищем директора White:");
        firms.Where(f => f.DirectorFullName.Contains("White")).ToList().ForEach(f => f.Print());

        Console.WriteLine("\nФірми, засновані більше 2 років тому:");
        firms.Where(f => (DateTime.Now - f.FoundationDate).TotalDays > 365 * 2).ToList().ForEach(f => f.Print());

        Console.WriteLine("\nФірми, засновані 123 дні тому:");
        firms.Where(f => (DateTime.Now - f.FoundationDate).TotalDays == 123).ToList().ForEach(f => f.Print());

        Console.WriteLine("\nФірми, директор Black і назва містить White:");
        firms.Where(f => f.DirectorFullName.Contains("Black") && f.Name.Contains("White")).ToList().ForEach(f => f.Print());

        List<Phone> phones = new List<Phone>
        {
            new Phone { Name="iPhone 12", Manufacturer="Apple", Price=999, ReleaseDate=DateTime.Now.AddYears(-2)},
            new Phone { Name="Galaxy S21", Manufacturer="Samsung", Price=850, ReleaseDate=DateTime.Now.AddYears(-1)},
            new Phone { Name="Pixel 5", Manufacturer="Google", Price=600, ReleaseDate=DateTime.Now.AddYears(-2)},
            new Phone { Name="Xiaomi Mi 11", Manufacturer="Xiaomi", Price=500, ReleaseDate=DateTime.Now.AddMonths(-6)},
            new Phone { Name="Nokia 3310", Manufacturer="Nokia", Price=50, ReleaseDate=DateTime.Now.AddYears(-10)}
        };

        Console.WriteLine($"\nКількість телефонів: {phones.Count()}");
        Console.WriteLine($"Телефони з ціною >100: {phones.Count(p => p.Price > 100)}");
        Console.WriteLine($"Телефони з ціною від 400 до 700: {phones.Count(p => p.Price >= 400 && p.Price <= 700)}");
        Console.WriteLine($"Телефони від Apple: {phones.Count(p => p.Manufacturer == "Apple")}");

        var minPricePhone = phones.OrderBy(p => p.Price).First();
        Console.WriteLine("\nТелефон з мінімальною ціною:");
        minPricePhone.Print();

        var maxPricePhone = phones.OrderByDescending(p => p.Price).First();
        Console.WriteLine("\nТелефон з максимальною ціною:");
        maxPricePhone.Print();

        var oldestPhone = phones.OrderBy(p => p.ReleaseDate).First();
        Console.WriteLine("\nНайстаріший телефон:");
        oldestPhone.Print();

        var newestPhone = phones.OrderByDescending(p => p.ReleaseDate).First();
        Console.WriteLine("\nНайновіший телефон:");
        newestPhone.Print();

        Console.WriteLine($"\nСередня ціна телефону: {phones.Average(p => p.Price)}");
    }
}
