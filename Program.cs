// See https://aka.ms/new-console-template for more information
public class HaloGeneric
{
    public void SapaUser<T>(T input)
    {
        Console.WriteLine("Halo " + input);
    }
}

class Program
{
    static void Main(string[] args)
    {

        HaloGeneric haloGeneric = new HaloGeneric();
        haloGeneric.SapaUser<string>("Dzulfaqar");
    }
}
