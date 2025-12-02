namespace Task5;

class Program
    {
        static void Main(string[] args)
        {
            // Aggregation
            var sales = new List<CashierSales>
            {
                new CashierSales { Cashier = "Alice", Amount = 500 },
                new CashierSales { Cashier = "Bob", Amount = 1200 },
                new CashierSales { Cashier = "Carol", Amount = 800 }
            };

            var totalCashiers = sales.Count();
            var totalSales = sales.Sum(s => s.Amount);
            var highest = sales.Max(s => s.Amount);
            var lowest = sales.Min(s => s.Amount);
            var average = sales.Average(s => s.Amount);

            Console.WriteLine($"Total Cashiers: {totalCashiers}, Total Sales: {totalSales}");
            Console.WriteLine($"Highest: {highest}, Lowest: {lowest}, Average: {average}");

            // Quantifier Operators
            var applicants = new List<Applicant>
            {
                new Applicant { Name = "John", Age = 17 },
                new Applicant { Name = "Zara", Age = 18 },
                new Applicant { Name = "Ali", Age = 19 }
            };

            var anyUnder18 = applicants.Any(a => a.Age < 18);
            var allAbove16 = applicants.All(a => a.Age > 16);

            Console.WriteLine($"Any under 18: {anyUnder18}, All above 16: {allAbove16}");

            // Element Operators
            var songs = new List<Song>
            {
                new Song { Title = "Song1", Duration = 200 },
                new Song { Title = "Song2", Duration = 300 },
                new Song { Title = "Song3", Duration = 600 }
            };

            var first = songs.First();
            var last = songs.Last();
            var firstLongSong = songs.First(s => s.Duration > 240);
            var safeLongSong = songs.FirstOrDefault(s => s.Duration > 600);

            Console.WriteLine($"First Song: {first.Title}, Last Song: {last.Title}");
            Console.WriteLine($"First long song (>240s): {firstLongSong.Title}");
            Console.WriteLine($"Safe long song (>600s): {(safeLongSong != null ? safeLongSong.Title : "None")}");
        }
    }

    class CashierSales
    {
        public string Cashier { get; set; }
        public double Amount { get; set; }
    }

    class Applicant
    {
        public string Name { get; set; }
        public int Age { get; set; }
    }

    class Song
    {
        public string Title { get; set; }
        public int Duration { get; set; } 
    }