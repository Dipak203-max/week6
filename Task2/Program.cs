namespace Task2;

class Program
{
    public delegate int Calculate(int a, int b);
    public delegate double DiscountStrategy(double price);

        // question 1 methods
        public static int Add(int a, int b) => a + b;
        public static int Subtract(int a, int b) => a - b;

        // question 2 methods
        public static double FestivalDiscount(double price) => price * 0.80;
        public static double SeasonalDiscount(double price) => price * 0.90;
        public static double NoDiscount(double price) => price;

        public static double CalculateFinalPrice(double originalPrice, DiscountStrategy strategy)
            => strategy(originalPrice);

        static void Main(string[] args)
        {
            Calculate calc = Add;
            Console.WriteLine(calc(5, 3));

            calc = Subtract;
            Console.WriteLine(calc(5, 3)); 

            double price = 1000;

            Console.WriteLine(CalculateFinalPrice(price, FestivalDiscount));  
            Console.WriteLine(CalculateFinalPrice(price, SeasonalDiscount));  
            Console.WriteLine(CalculateFinalPrice(price, NoDiscount));        
            
            Console.WriteLine(CalculateFinalPrice(price, p => p * 0.70));    
        }
}