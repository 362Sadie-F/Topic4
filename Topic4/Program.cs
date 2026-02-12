namespace Topic4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string userName;
            int age;
            Console.Write("ENTER username: ");
            userName = Console.ReadLine();
            Console.WriteLine("Your username is " + userName);
            Console.ReadLine();
            Console.WriteLine("    ");
            Console.Write("ENTER age: ");
            age = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Your age is: " + age);
            Console.ReadLine();
        }
    }
}
