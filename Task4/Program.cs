namespace Task4;

class Program
{
    static void Main(string[] args)
    {
        // 1. Projection
        var numbers = new List<int> { 1, 2, 3, 4, 5 };
        var squared = numbers.Select(n => n * n);
        Console.WriteLine(string.Join(", ", squared));

        // 2. Filtering
        var books = new List<Book>
        {
            new Book { Title = "C#", Price = 800 },
            new Book { Title = "ASP.NET", Price = 1200 },
            new Book { Title = "SQL", Price = 900 }
        };
        var premiumBooks = books.Where(b => b.Price > 1000);
        foreach (var b in premiumBooks) Console.WriteLine(b.Title);

        // 3. Sorting
        var students = new List<Student>
        {
            new Student { Name = "Dipak" },
            new Student { Name = "Ram" },
            new Student { Name = "Hari" }
        };
        var sorted = students.OrderBy(s => s.Name);
        foreach (var s in sorted) Console.WriteLine(s.Name);
    }
}

class Book
{
    public string Title { get; set; }
    public int Price { get; set; }
}

class Student
{
    public string Name { get; set; }
}