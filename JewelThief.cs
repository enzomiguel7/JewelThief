using System.Net.Http.Headers;

class Program
{
    static void Main(string[] args)
    {
        SafeOwner owner = new SafeOwner();
        Safe safe = new Safe();
        JewelThief jewelThief = new JewelThief();
        jewelThief.OpenSafe(safe, owner);
        Console.ReadKey(true);
    }
}
class Safe
{
    private string contents = "precious jewels";
    private string safeCombination = "12345";

    public string Open(string combination)
    {
        if (combination == safeCombination) {return contents;}
        return "";
    }

    public void PickLock(Locksmith lockpicker)
    {
        lockpicker.Combination = safeCombination;
    }
}

class SafeOwner
{
    private string valuables = "";

    public void ReceiveValuables(string safeContents)
    {
        valuables = safeContents;
        Console.WriteLine($"thank you for returning my {valuables}!");
    }
}

class Locksmith
{
    public void OpenSafe(Safe safe, SafeOwner owner)
    {
        safe.PickLock(this);
        string safeContens = safe.Open(Combination);
        ReturnContents(safeContens, owner); 
    }

    public string Combination {private get; set;}

    protected virtual void ReturnContents(string safeContens, SafeOwner owner)
    {
        owner.ReceiveValuables(safeContens);
    }
}

class JewelThief : Locksmith
{
    private string StolenJewels;
    protected override void ReturnContents(string safeContens, SafeOwner owner)
    {
        StolenJewels = safeContens;
        Console.WriteLine($"I'm stealing the jewels! I stole: {StolenJewels}");
    }
}