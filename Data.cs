using System;
class Data
{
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
    private int debitCard;
    private int creditCard;
    public int DebitCard{
        get;set;
    }
    public int CreditCard{
        get;set;
    }
}
