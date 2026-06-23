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
            System.Console.WriteLine("To choose your option below. press 1-6: \n 1 is for deposit \n 2 is for withdraw \n 3 is for create account \n 4 is for delete account \n 5 is get a loan \n 6 transfer money");
            System.Console.WriteLine("Enter number options or hit 0 to quit:");
            type = Int32.Parse(Console.ReadLine());
            try
            {
                switch (type)
                {
                    case 1:
                    System.Console.WriteLine("deposit");
                    string name = Ask_user_name();
                    int id = Ask_user_id();
                    int amount = Ask_user_amount();
                    if (name == data.Name && id == data.Id)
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
                    System.Console.WriteLine("Thank you for your time. See you soon");
                    break;
                }
            }
            catch(FormatException ex)
            {
                System.Console.WriteLine("You must type a number");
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
        string name = Ask_user_name();
        Random random = new Random();
        int ids = random.Next(1000000,9999999);
        int amount = Ask_user_amount();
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
        int id = Ask_user_id();
        int amount_withdraw = Ask_user_amount();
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
    public string Ask_user_name()
    {
        System.Console.WriteLine("Please enter your name");
        string name = Console.ReadLine();
        return name;
    }
    public int Ask_user_amount()
    {
        System.Console.WriteLine("Enter the amount you want to withdraw");
        int amount_withdraw = Int32.Parse(Console.ReadLine());
        return amount_withdraw;
    }
    public int Ask_user_id()
    {
        System.Console.WriteLine("Please enter your id");
        int id = Int32.Parse(Console.ReadLine());
        return id;
    }


    public void Close_Account()
    {
        string name = Ask_user_name();
        int id = Ask_user_id();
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
        int amount = Ask_user_amount();
        int year = 3;
        int result = 1 * year;
        double total = amount * Math.Pow(1 + interest_rate/1, result);
        System.Console.WriteLine($"The amount you have to pay in {year} is " + total);
        return total;
    }
    public void Transfer()
    {
        string path = "/home/finndanger/MyBankAcc/";
        string user_name = Ask_user_name();
        int amount = Ask_user_amount();
        System.Console.WriteLine("Please enter transfer account");
        string guest = Console.ReadLine();

        string contents = System.IO.File.ReadAllText($@"{path}" + "output.json");

        dynamic new_data = JsonConvert.DeserializeObject<Data[]>(contents);
        bool name = false;
        bool guest_name = false;
        foreach(var item in new_data)
        {
            if (user_name == item.Name)
            {
                name = true;
            }
            else if(guest == item.Name)
            {
                guest_name = true;
            }
        }
        foreach(var item in new_data)
        {
            
            try
            {
                if(!name || !guest_name)
                {
                    System.Console.WriteLine("One of the name is not exist");
                    break;
                }
                System.Console.WriteLine($"{item.Name} + {item.Amount} + {item.Id} + {item.Type}");
                if(item.Name == user_name)
                {
                    item.Amount -= amount;
                }
                if(item.Name == guest)
                {
                    item.Amount += amount;
                }
                System.Console.WriteLine($"{item.Name} + {item.Amount} + {item.Id} + {item.Type}");
            } catch(NullReferenceException ex)
            {
                System.Console.WriteLine("Oh no something is wrong");
            
                string output = Newtonsoft.Json.JsonConvert.SerializeObject(new_data, Newtonsoft.Json.Formatting.Indented);
                File.WriteAllText($@"{path}" + "output.json", output);
            }
        }

        string output_2 = Newtonsoft.Json.JsonConvert.SerializeObject(new_data, Newtonsoft.Json.Formatting.Indented);
        File.WriteAllText($@"{path}" + "output.json", output_2);
    }
}