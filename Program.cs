using System;
using firstprogram;
namespace firstprogram
{
    public interface Inameprovider
    {
        string Getname();
    }
    public class Realnameprovider : Inameprovider {
        public string Getname()
        {
            return "Vishal Mishra";
        }
    }
    public class NamePrinter{
        public void Print(Inameprovider provider)
        {
            Console.WriteLine(provider.Getname());
        }
    }
}
class Program{
    static void Main()
    {
        Inameprovider im = new Realnameprovider();
        NamePrinter name = new NamePrinter();
        name.Print(im);
    }
}