using System;
class Data
{
    BankAccount bankAccount = new BankAccount();
    private int amount;
    public int Amount
    {
        get
        {
            return amount;
        }   
        set
        {
            if(amount > 10000)
            {
                bankAccount.Deposit(name, amount, id);
                System.Console.WriteLine("We need to take some paper work");
            }else if(amount > 100000)
            {
                bankAccount.Deposit(name, amount, id);
                System.Console.WriteLine("We need to let our manager know");
            }
            else
            {   
                amount = value;   
            }
        }
    }
    private string name;
    public string Name
    {
        get
        {
            return name;
        }
        set
        {
            name = value;
        }
    }
    private int id;
    public int Id
    {
        get
        {
            return id;
        }
        set
        {
            id = value;
        }
    }
    private string type;
    public string Type
    {
        get
        {
            return type;
        }
        set
        {
            type = value;
        }
    }
    public Data(string name, int id, int amount, string type)
    {
        Amount = amount;
        Name = name;
        Id = id;
        Type = type;
    }
    private int debitCard;
    private int creditCard;
    public int DebitCard{
        get;set;
    }
    public int CreditCard{
        get;set;
    }
}
