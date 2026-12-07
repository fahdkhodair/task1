using System;
namespace task1
{
    internal class Program
    {
        private static object? smallRooms;
        private static object? largeRooms;
        private static object? smallPrice;
        private static object? largePrice;
        private static object? cost;

        static void Main(string[] args)
        {
            const decimal smallprice = 25m;
            const decimal largeprice = 35m;
            const decimal tax = 0.06m;
            Console.WriteLine("Islam's Carpet Cleaning Service");
            Console.Write("Enter number of small rooms: ");
            int smallrooms = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter number of large rooms: ");
            int largerooms = Convert.ToInt32(Console.ReadLine());
            decimal smallroomprice = smallrooms * smallprice;
            decimal largeroomprice = largerooms * largeprice;
            decimal subtotal = smallroomprice + largeroomprice;
            decimal taxamount = subtotal * tax;
            decimal total = subtotal + taxamount;
            Console.WriteLine("\nEstimate for carpet cleaning service");
            Console.WriteLine($"Number of small carpets: {smallrooms}");
            Console.WriteLine($"Number of large carpets: {largerooms}");
            Console.WriteLine($"Price per small room: ${smallprice}");
            Console.WriteLine($"Price per large room: ${largeprice}");
            Console.WriteLine($"Cost: ${subtotal:F2}");
            Console.WriteLine($"Tax: ${taxamount:F2}");
            Console.WriteLine($"Total estimate: ${total:F2}");
            Console.WriteLine("This estimate is valid for 30 days.");
        }
    }
}