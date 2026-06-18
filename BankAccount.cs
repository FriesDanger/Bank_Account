class BankAccount
{
    static void Main(string[] args)
    {    
        System.Console.WriteLine("Hello World");
    }
    public void Transaction()
    {
        string type = Console.ReadLine();
        switch (type)
        {
            case "deposit":
            break;
            case "widthdraw":
            break;
            case "create account":
            break;
            case "close account":
            break;
            case "transfer":
            break;
            default:
            break;
        }
    }
    int limit = 0;
    /// <summary>
    /// create debit or credit account for users
    /// </summary>
    /// <param name="amount"></param>
    /// <param name="type"></param>
    /// <returns></returns>
    public void CreateAccount(int amount, string type)
    {
        Console.ReadLine();
        string Acctype = type;

        if(amount <= 0)
        {
            System.Console.WriteLine("YOu can't create account with negative number");
        }
        //check the file type
        if(Acctype == "debit")
        {
            limit = 1;
            Deposit(amount);
            
        }else if(Acctype == "credit")
        {
            int creditScore = 750;
            limit = 1000;
        }
    }
    /// <summary>
    /// Add transaction amount in debit
    /// </summary>
    /// <returns></returns>
    public int Deposit(int amount)
    {
        return 0;
    }   

    /// <summary>
    /// Add transaction amount in credit 
    /// </summary>
    /// <param name="transction"></param>
    /// <param name="creditScore"></param>
    /// <returns></returns>
    public int AddCredit(int transction, int creditScore)
    {
        if(creditScore >= 750)
        {
            limit = 1000;
        }
        return limit;
    }   
    public int Widthraw(int id, int amount)
    {
        //if (!id)
        {
            System.Console.WriteLine("Id does not found in our current system");
        }
        return 0;
    }
}