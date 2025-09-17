namespace loopar_uppgift_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Skrive in ett tal");
            int gånger = Convert.ToInt32(Console.ReadLine());
            for (int i = 1; i <= 10; i++) 
            { 
                Console.WriteLine( gånger*i );
            }
        }
    }
}
