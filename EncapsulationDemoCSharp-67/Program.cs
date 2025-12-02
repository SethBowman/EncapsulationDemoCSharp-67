namespace EncapsulationDemoCSharp_67;

class Program
{
    static void Main(string[] args)
    {
        var seth = new Person();

        var currentWalletAmount = seth.CheckFunds();
        Console.WriteLine($"Current Wallet State: ${currentWalletAmount}");
        
        seth.AddFunds(223.65);
        
        currentWalletAmount = seth.CheckFunds();
        Console.WriteLine($"Current Wallet State: ${currentWalletAmount}");
        
        seth.RemoveFunds(54.89);
        
        currentWalletAmount = seth.CheckFunds();
        Console.WriteLine($"Current Wallet State: ${currentWalletAmount}");
    }
}
