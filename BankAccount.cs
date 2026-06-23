using System;
using Newtonsoft.Json;
class BankAccount
{
    Data data;
    public void Transaction()
    {
        int type = 1;
        while(type != 0)
        {
            System.Console.WriteLine("Enter number options or hit 0 to quit:");
            type = Int32.Parse(Console.ReadLine());
            switch (type)
            {
                case 1:
                System.Console.WriteLine("deposit");
                System.Console.WriteLine("Please enter your name");
                string name3 = Console.ReadLine();
                System.Console.WriteLine("Please enter your id");
                int id = Int32.Parse(Console.ReadLine());
                System.Console.WriteLine("Enter the amount you want to deposit");
                int amount = Int32.Parse(Console.ReadLine());
                if (name3 == data.Name && id == data.Id)
                    {
                        data.Amount += amount;
                    }
                System.Console.WriteLine("Your total amount " + data.Amount);
                break;
                case 2:
                Widthraw();
                break;
                case 3:
                CreateAccount();
                break;
                case 4:
                Close_Account();
                System.Console.WriteLine("your account is closed");
                break;
                case 5:
                Loan();
                System.Console.WriteLine("money is loaned");
                break;
                case 6:
                System.Console.WriteLine("Begin transfer");
                Transfer();
                System.Console.WriteLine("your account has been transfered sucessfully");
                break;
                default:
                System.Console.WriteLine("You have not enter valid option. Please try again.");
                break;
            }
        }
    }
    int limit = 0;
    /// <summary>
    /// create debit or credit account for users
    /// </summary>
    /// <param name="amount"></param>
    /// <param name="type"></param>
    /// <returns></returns>
    public void CreateAccount()
    {
        System.Console.WriteLine("Enter debit or credit: ");
        string Acctype = Console.ReadLine();
        System.Console.Write("Enter your name");
        string name = Console.ReadLine();
        Random random = new Random();
        int ids = random.Next(1000000,9999999);
        System.Console.WriteLine("Enter the amount of money you wish");
        int amount = Int32.Parse(Console.ReadLine());
        try
        {
            data = new Data(name, ids, 0, Acctype);    
            System.Console.WriteLine(data.Name);
            System.Console.WriteLine(data.Id);
            System.Console.WriteLine(data.Amount);
            System.Console.WriteLine(data.Type);
            if(Acctype == "debit")
            {
                System.Console.WriteLine("begin to create a debit acc");
                Deposit(name, amount, ids);
                return;
            }
            else if(Acctype == "credit")
            {
                //int creditScore = 750;
                data.Amount -= 1000;
                System.Console.WriteLine("begin to deposit money to credit acc");
                Deposit(name, amount, ids);
            }
        }
        catch (NotFiniteNumberException ex)
        {
            System.Console.WriteLine(ex);
            Console.WriteLine("You must enter a positive number");
        }
        
    }
    /// <summary>
    /// Add transaction amount in debit
    /// </summary>
    /// <returns></returns>
    public int Deposit(string name, int amount, int id)
    {
        //How to locally create a list and store id 
        //will change this and add object later
        int currentAmount = 0;
        if(data.Type == "debit" && data.Id == id)
        {
           data.Amount += amount;   
           System.Console.WriteLine("You have sucessfully deposit from " + data.Name + " with " + data.Amount);
        }
        else if (data.Type == "credit" && data.Id == id)
        {
            System.Console.WriteLine("You have sucessfully deposit from " + data.Name + " with " + amount);

            data.Amount += amount;   

            System.Console.WriteLine("Your current balance" + data.Amount);
            //creditScore ++;
        }
        return currentAmount;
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
    public int Widthraw()
    {
        System.Console.WriteLine("Please enter your id");
        int id = Int32.Parse(Console.ReadLine());
        System.Console.WriteLine("Enter the amount you want to withdraw");
        int amount_withdraw = Int32.Parse(Console.ReadLine());
        if (data.Id != id)
        {
            System.Console.WriteLine("Id does not found in our current system");
            return 0;
        }
        else
        {
            data.Amount -= amount_withdraw;
            System.Console.WriteLine("Your current money: " + data.Amount);
        }
        return 0;
    }
    public void Ask_user()
    {
        string name = Console.ReadLine();
        int amount = Int32.Parse(Console.ReadLine());
        int id = Int32.Parse(Console.ReadLine());
    }

    public void Close_Account()
    {
        System.Console.WriteLine("Please enter your name");
        string name = Console.ReadLine();
        System.Console.WriteLine("Please enter your id");
        int id = Int32.Parse(Console.ReadLine());
        if(name == data.Name && id == data.Id)
        {
            data.Name = "";
            data.Id = 0;
            data.Amount = 0;
        }
        System.Console.WriteLine("Your name is " + data.Name + " and your id is" + data.Id);
    }
    public double Loan()
    {
        double interest_rate = .03;
        System.Console.WriteLine("amount you want to get");
        int amount = Int32.Parse(Console.ReadLine());
        int year = 3;
        int result = 1 * year;
        double total = amount * Math.Pow(1 + interest_rate/1, result);
        System.Console.WriteLine($"The amount you have to pay in {year} is " + total);
        return total;
    }
    public void Transfer()
    {
        string path = "/home/finndanger/MyBankAcc/";
        System.Console.WriteLine("Please enter your name");
        string name_321 = Console.ReadLine();
        System.Console.WriteLine("Please enter the transfer amount");
        int amount = Int32.Parse(Console.ReadLine());
        System.Console.WriteLine("Please enter transfer account");
        string guest = Console.ReadLine();

        string contents = System.IO.File.ReadAllText($@"{path}" + "output.json");

        dynamic new_data = JsonConvert.DeserializeObject<Data[]>(contents);

        foreach(var item in new_data)
        {
            System.Console.WriteLine($"{item.Name} + {item.Amount} + {item.Id} + {item.Type}");
            if(item.Name == name_321)
            {
                item.Amount -= amount;
            }
            if(item.Name == guest)
            {
                item.Amount += amount;
            }
            System.Console.WriteLine($"{item.Name} + {item.Amount} + {item.Id}");
        }

        string output = Newtonsoft.Json.JsonConvert.SerializeObject(new_data, Newtonsoft.Json.Formatting.Indented);
        File.WriteAllText($@"{path}" + "output.json", output);
    }
}
    /*Deposit(){
        string name = Ask_user();
        int amount = IntToString.(Ask_user());
        int id = Ask_user();
    }

    public string[] CheckSystem(){
        string name = Console.ReadLine();
        int id = Int32.Parse(Console.ReadLine());
        string amount = Console.ReadLine();
        data = file_name.read();
        if(data.Name == name && data.Id == id){
            console.WriteLine("Valid User");
        }
        string[] data = new string[2];
        data.Push(name);
        data.Push(id);

    }











    */