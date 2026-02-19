using System;
using System.Collections.Generic;

public class MathConstants
{
    public const double Pi = 3.1415926535;
    public static readonly double E = 2.7182818284;
}


public class Book
{
    public readonly string Title;
    public string Author;
    public int Pages;

    public Book(string title, string author, int pages)
    {
        Title = title;
        Author = author;
        Pages = pages;
    }

    public void PrintInfo()
    {
        string authorDisplay = Author ?? "Автор неизвест";
        Console.WriteLine($"Название: {Title}, Автор: {authorDisplay}, Страниц: {Pages}");
    }
}


public class Library
{
    public const int MaxBooks = 1000;
    private Book[] _catalog;
    private string? _name;

    public string? Name
    {
        get { return _name; }
        set { _name = value; }
    }

    public Library()
    {
        _catalog = new Book[MaxBooks];
    }

    public void AddBook(Book book)
    {
        for (int i = 0; i < _catalog.Length; i++)
        {
            if (_catalog[i] == null)
            {
                _catalog[i] = book;
                Console.WriteLine($"Книга '{book.Title}' добавлена");
                return;
            }
        }
        Console.WriteLine("Библиотека полная");
    }
}


public class Student
{
    public string Name { get; }
    private string _email;
    private List<int> _grades;

    public string Email
    {
        get { return _email; }
        set
        {
            if (value == null || value.Contains('@'))
                _email = value;
        }
    }

    public IReadOnlyList<int> Grades => _grades.AsReadOnly();

    public Student(string name)
    {
        if (string.IsNullOrEmpty(name))
            throw new ArgumentNullException(nameof(name));

        Name = name;
        _email = null;
        _grades = new List<int>();
    }

    public void AddGrade(int grade)
    {
        _grades.Add(grade);
    }
}


public class Product
{
    public readonly int Id;
    public readonly string Name;
    public decimal Price { get; set; }

    public Product(int id, string name, decimal price)
    {
        Id = id;
        Name = name;
        Price = price;
    }
}

public class Customer
{
    public readonly int Id;
    public string FullName { get; set; }
    public string? Address { get; set; }

    public Customer(int id, string fullName)
    {
        Id = id;
        FullName = fullName;
    }
}

public class Order
{
    public readonly int OrderId;
    public readonly Customer Customer;
    private List<Product> _products;

    public IReadOnlyList<Product> Products => _products.AsReadOnly();

    public Order(int orderId, Customer customer)
    {
        if (customer == null)
            throw new ArgumentNullException(nameof(customer));

        OrderId = orderId;
        Customer = customer;
        _products = new List<Product>();
    }

    public void AddProduct(Product product)
    {
        _products.Add(product);
    }

    public decimal TotalPrice
    {
        get
        {
            decimal total = 0;
            foreach (var product in _products)
                total += product.Price;
            return total;
        }
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Задача 1");
        Console.WriteLine($"Pi = {MathConstants.Pi}");
        Console.WriteLine($"E = {MathConstants.E}");

        Console.WriteLine("\nЗадача 2-3");
        Book book1 = new Book("Война и мир", "Толстой", 1300);
        Book book2 = new Book("Неизвестная книга", null, 200);

        book1.PrintInfo();
        book2.PrintInfo();

        Console.WriteLine("\nЗадача 4");
        Library library = new Library();
        library.Name = "Городская библиотека";
        Console.WriteLine($"Библиотека: {library.Name}");
        Console.WriteLine($"Максимум книг: {Library.MaxBooks}");

        library.AddBook(book1);
        library.AddBook(book2);

        Console.WriteLine("\nЗадача 5");
        Student student = new Student("Айдамир Ахмедов");
        student.AddGrade(5);
        student.AddGrade(4);
        student.Email = "Aidamir@mail.com";

        Console.WriteLine($"Студент: {student.Name}, Email: {student.Email}");
        Console.Write("Оценки: ");
        foreach (var grade in student.Grades)
            Console.Write($"{grade} ");
        Console.WriteLine();

        Console.WriteLine("\nЗадача 6");
        Customer customer = new Customer(1, "Анна Смирнова");
        customer.Address = "Москва, ул. Ленина 10";

        Product p1 = new Product(101, "Ноутбук", 50000);
        Product p2 = new Product(102, "Мышь", 1500);

        Order order = new Order(1001, customer);
        order.AddProduct(p1);
        order.AddProduct(p2);

        Console.WriteLine($"Заказ #{order.OrderId}");
        Console.WriteLine($"Клиент: {order.Customer.FullName}, Адрес: {order.Customer.Address}");
        Console.WriteLine("Товары:");
        foreach (var product in order.Products)
            Console.WriteLine($"- {product.Name}: {product.Price} руб.");
        Console.WriteLine($"Итого: {order.TotalPrice} руб.");
    }
}