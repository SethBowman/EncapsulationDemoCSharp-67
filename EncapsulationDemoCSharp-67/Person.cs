namespace EncapsulationDemoCSharp_67;

public class Person
{
    //properties
    public string Name { get; set; }
    public int Age { get; set; }
    
    //fields
    private double _wallet;
    
    //methods (public) that access our private member
    public double CheckFunds()
    {
        return _wallet;
    }

    public void AddFunds(double amount)
    {
        _wallet += amount;
    }

    public void RemoveFunds(double amount)
    {
        _wallet -= amount;
    }
}