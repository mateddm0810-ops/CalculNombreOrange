namespace CalculSurface;

class Program
{
    static void Main(string[] args)
    {    Console.WriteLine("Nombre total d'orange "); 

        int nombreTotalOranges,part,nombreEleves,nombreOrangesRestants;

        Console.WriteLine("Bonjour,Nombre Total Oranges "); 

        nombreTotalOranges = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("NombreEleves");

        nombreEleves = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("La part de chaque eleves");

        part = nombreTotalOranges / nombreEleves;
        nombreOrangesRestants = nombreTotalOranges % nombreEleves;

        Console.WriteLine("La part de chaque eleves : " + part);

        Console.WriteLine("Le nombre d'oranges restants que le sage recevra : " +nombreOrangesRestants);

       

        
    }
    
}
