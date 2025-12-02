namespace Task6;

class Program
{
    static void Main(string[] args)
    {
        var bookings = new List<TourBooking>
        {
            new TourBooking { CustomerName = "Dipak", Destination = "Kathmandu", IsInternational = false, Price = 15000, DurationInDay = 6 },
            new TourBooking { CustomerName = "Sara", Destination = "Pokhara", IsInternational = false, Price = 12000, DurationInDay = 5 },
            new TourBooking { CustomerName = "Raju", Destination = "Kathmandu", IsInternational = false, Price = 8000, DurationInDay = 3 },
            new TourBooking { CustomerName = "Alisha", Destination = "Tokyo", IsInternational = true, Price = 20000, DurationInDay = 7 }
        };

        var filtered = bookings
            .Where(b => b.Price > 10000 && b.DurationInDay > 4)
            .Select(b => new
            {
                b.CustomerName,
                b.Destination,
                Category = b.IsInternational ? "International" : "Domestic",
                b.Price
            })
            .OrderBy(b => b.Category)
            .ThenBy(b => b.Price);

        foreach (var item in filtered)
            Console.WriteLine($"{item.CustomerName} - {item.Destination} ({item.Category}) - Rs.{item.Price}");
    }
}

class TourBooking
{
    public string CustomerName { get; set; }
    public string Destination { get; set; }
    public bool IsInternational { get; set; }
    public double Price { get; set; }
    public int DurationInDay { get; set; }
}
