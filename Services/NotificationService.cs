namespace FoodDeliveryAPI.Services
{
    public class NotificationService
    {
        public void SendNotification(string recipient, string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;

            Console.WriteLine();
            Console.WriteLine("----------------------------------------------------");
            Console.WriteLine("                 NEW NOTIFICATION");
            Console.WriteLine("====================================================");
            Console.WriteLine($"To      : {recipient}");
            Console.WriteLine($"Time    : {DateTime.Now}");
            Console.WriteLine();
            Console.WriteLine(message);
            Console.WriteLine(".....................................................");
            Console.WriteLine();

            Console.ResetColor();
        }
    }
}