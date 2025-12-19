//assignment 1
Console.WriteLine("Hello ");
Console.WriteLine("Please enter the following information");
Console.WriteLine("Your Name");
string name = Console.ReadLine();
Console.WriteLine("Your age");
double age = Convert.ToDouble(Console.ReadLine());
Console.WriteLine("Your Monthly salary");
double Monthly = Convert.ToDouble(Console.ReadLine());
Console.WriteLine("Number of daily working hours");
double hours = Convert.ToDouble(Console.ReadLine());
Console.WriteLine($" {name} ");
double age_1 = age + 4;
Console.WriteLine($" Your age after four years = {age_1}");
double hours_1= hours * 30;
Console.WriteLine($" Number of monthly working hours = {hours_1}");
double hours_2 = (hours * 30) * 12;
Console.WriteLine($" Number of annual working hours = {hours_2}");
double Monthly_1 = Monthly * 12;
Console.WriteLine($" Your annual salary = {Monthly_1}");
double Monthly_2 = Monthly / 30;
Console.WriteLine($" Your average daily income = {Monthly_2}");



///////////////////////////////////////////////////////////////////
///
//assignment 2
Console.WriteLine("Please enter the following information");
Console.WriteLine("Product price");
double price = Convert.ToDouble(Console.ReadLine());
Console.WriteLine("Number of pieces to be purchased");
int Pieces = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Client type VIP or regular");
string Client = Console.ReadLine();
string Client_1 = Client.ToLower();

if (Client_1 == "vip")
{
    Console.WriteLine("You will receive a 20% discount");
    double price_1 = (price - (price * 0.2));
    Console.WriteLine($"the price :{price}  Price after discount per piece = {price_1}");
    double price_2 = (price_1 * Pieces);
    Console.WriteLine($"Your order price is after discount = {price_2}");
}
else if (Client_1 == "regular")
{
    if (Pieces > 5)
    {
        Console.WriteLine("You will receive a 10% discount");
        double price_2 = (price - (price * 0.1));
        Console.WriteLine($"the price :{price}  Price after discount per piece = {price_2}");
        double price_3 = (price_2 * Pieces);
        Console.WriteLine($"Your order price is after discount = {price_3}");
    }
    else
    {
        double price_4 = (price * Pieces);
        Console.WriteLine($"Your order price  = {price_4}");
    }
}
else
{
    Console.WriteLine("The selected customer type is incorrect.");
}