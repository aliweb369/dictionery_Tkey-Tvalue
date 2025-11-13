using dictionery_Tkey_Tvalue;

class Program
{
    static void Main(string[] args)
    {
        var storage = new KeyStorage<string, int>();
        storage.Add("year", 33);
        storage.Add("poeng", 12);

        Console.WriteLine(storage.Get("year"));
        Console.WriteLine(storage.ContainsKey("poend"));
    }
}