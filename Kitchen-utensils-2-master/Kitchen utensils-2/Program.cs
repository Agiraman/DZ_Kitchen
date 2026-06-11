using Kitchen_utensils_2.Models;

public class Program
{
    public static int Main(string[] args)
    {
        
        Povar povar = new Povar("Боб", 43);
        Products products = new Products("Хлеб", "Борщ", "Оливье");

        Glass glass = new Glass("хрустальный стакан", "0", 250.0, 150.0);

        Console.WriteLine(povar.СookIsUsingKnife());
        Console.WriteLine(povar.PovarRezatBread(products.Bread));
        Console.WriteLine();

        Console.WriteLine(povar.СookIsUsingSpoon());
        Console.WriteLine(povar.PovarMixed(products.Soup));
        Console.WriteLine();

        Console.WriteLine(povar.СookIsUsingFork());
        Console.WriteLine(povar.PovarGonovit(products.Salat));
        Console.WriteLine();

        Console.WriteLine(povar.FullWater(glass.GlassType));








        //Glass glass = new Glass("Кружка", 250, 0, 100);
        //glass.FullWater("Фужер");

        //Console.ReadLine(); // Чтобы консоль не закрылась


        return 0;
    }


}
