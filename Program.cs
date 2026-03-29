// See https://aka.ms/new-console-template for more information
public class DataGeneric<T>
{
    private T Data;

    public DataGeneric(T data)
    {
        this.Data = data;
    }

    public void PrintData()
    {
        Console.WriteLine("Data tersimpan : " + Data);
    }
}
class Program
{
    static void Main(string[] args)
    {
 
        DataGeneric<string> dataGeneric = new DataGeneric<string>("103022400066"); 
        dataGeneric.PrintData();
    }
}