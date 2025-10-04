namespace Uppgift_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Sätt Console.ForegroundColor till en färg (t.ex. ConsoleColor.Green).
            // Skriv ut en rad text i den färgen.
            //Byt till en annan färg och skriv ut en ny rad.
            //Avsluta med Console.ResetColor() för att återställa färgerna.

            // Jag börjar med den första 
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(" nu har vi ändrat färgen till röd ");

            // vi ska ändra annan färg med annan text
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(" andra färgen som är green ");

            // nu ska jag rensa alla färgen och för att återställa den vanliga färgen vi hade från början
            Console.ResetColor();
            Console.WriteLine(" nu ska vi rensa färgerna ");

            // nu ska vi andra backgrundfärgen
            Console.BackgroundColor = ConsoleColor.White;
                
            
        }
    }
}
