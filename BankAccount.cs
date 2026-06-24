using System;
using Newtonsoft.Json;

class BankAccount
{

    string path = "/home/finndanger/MyBankAcc/";
    
    Data data;    
    /// <summary>
    /// Give user options for using their bank accounts or open a new one.
    /// </summary>
    public void Transaction()
    {
        //Read the json file
        string contents = System.IO.File.ReadAllText($@"{path}" + "output.json");
        //turn string to object that can modify
        dynamic new_data = JsonConvert.DeserializeObject<Data[]>(contents);
        //set condition to 1 for the while loop
        int type = 1;
        while(type != 0)
        {                
            System.Console.WriteLine("To choose your option below. press 1-6: \n 1 is for deposit \n 2 is for withdraw \n 3 is for create account \n 4 is for delete account \n 5 is get a loan \n 6 transfer money");
            System.Console.WriteLine("Enter number options or hit 0 to quit:");
            type = Int32.Parse(Console.ReadLine());
            //let user know that the number need to be in the range options
            if(type < 0 || type > 6)
            {
                System.Console.WriteLine("You have to type number in the option");
                continue;
            }
            //extend options to user for their bank
            try
            {
                switch (type)
                {
                    //deposit money to their bank 
                    case 1:
                        System.Console.WriteLine("deposit");
                        Deposit(new_data);
                    break;
                    //widthraw money from their bank
                    case 2:
                        Widthraw(new_data);
                    break;
                    //create a new bank account
                    case 3:
                        CreateAccount();
                    break;
                    //close the bank acount
                    case 4:
                        Close_Account();
                        System.Console.WriteLine("your account is closed");
                    break;
                    //loan money
                    case 5:
                        Loan();
                        System.Console.WriteLine("money is loaned");
                    break;
                    //transfer money 
                    case 6:
                        System.Console.WriteLine("Begin transfer");
                        Transfer(new_data);
                        System.Console.WriteLine("your account has been transfered sucessfully");
                    break;
                    default:
                        System.Console.WriteLine("Thank you for your time. See you soon");
                    break;
                }
            }
            //catching non-number format
            catch(FormatException ex)
            {
                System.Console.WriteLine("You must type a number");
                System.Console.WriteLine(ex);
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
                Deposit(name);
                return;
            }
            else if(Acctype == "credit")
            {
                //int creditScore = 750;
                data.Amount -= 1000;
                System.Console.WriteLine("begin to deposit money to credit acc");
                Deposit(name);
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
    public int Deposit(dynamic new_data)
    {
        //Ask user information
        string name = Ask_user_name();
        int id = Ask_user_id();
        int amount = Ask_user_amount();
        int currentAmount = 0;
        //run through customer's database
        foreach(var customer in new_data)
        {
            //set condition
            //finding the right customer data
            if(customer.Name == name && customer.Id == id)
            {
                customer.Amount += amount;
                System.Console.WriteLine("Your total amount:" + customer.Amount);
            }
        }
        //save the data by serialize and save it.
        Serializer(new_data);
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
        //intial new credit score
        if(creditScore >= 750)
        {
            limit = 1000;
        }
        return limit;
    }   
    /// <summary>
    /// Widthraw money from user bank account
    /// </summary>
    /// <param name="new_data"></param>
    /// <returns></returns>
    public int Widthraw(dynamic new_data)
    {
        //ask user id and amount
        int id = Ask_user_id();
        int amount_withdraw = Ask_user_amount();
        //run through the user's database
        foreach(var customer in new_data)
        {
            //check user id
            if(customer.Id == id)
            {
                //widthraw the money from the user bank
                customer.Amount -= amount_withdraw;
                System.Console.WriteLine("Your remaining amount: " + customer.Amount);
            }
        }
        Serializer(new_data);
        return 0;
    }
    

    /// <summary>
    /// Close the bank account and user information
    /// </summary>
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
    /// <summary>
    /// Let user loan certain type of money
    /// </summary>
    /// <returns></returns>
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
    /// <summary>
    /// Transfer money from user to other bank Account
    /// </summary>
    /// <param name="new_data"></param>
    public void Transfer(dynamic new_data)
    {
        //Ask user name, amount they want, and the target account they want to send
        string user_name = Ask_user_name();
        int amount = Ask_user_amount();
        string guest = Ask_user_name();
        //set condition 
        bool name = false;
        bool guest_name = false;
        //run through each user database
        foreach(var item in new_data)
        {
            //check if user name exist
            if (user_name == item.Name)
            {
                name = true;
            }
            //check if guest name exist
            else if(guest == item.Name)
            {
                guest_name = true;
            }
        }
        //run through each user data base
        foreach(var item in new_data)
        {
            
            try
            {   
                //if name nor guest exist. Close the transfer transaction.
                if(!name || !guest_name)
                {
                    System.Console.WriteLine("One of the name is not exist");
                    break;
                }
                System.Console.WriteLine($"{item.Name} + {item.Amount} + {item.Id} + {item.Type}");
                //take user money away
                if(item.Name == user_name)
                {
                    item.Amount -= amount;
                }
                //add it to guest bank account
                if(item.Name == guest)
                {
                    item.Amount += amount;
                }
                System.Console.WriteLine($"{item.Name} + {item.Amount} + {item.Id} + {item.Type}");
            } 
            //catch null error
            catch(NullReferenceException ex)
            {
                System.Console.WriteLine("Oh no something is wrong");
                System.Console.WriteLine(ex);
                Serializer(new_data);
            }
        }
        //serialize and save it to the file
        Serializer(new_data);
    }
    /// <summary>
    /// convert string to object, then save it to the file
    /// </summary>
    /// <param name="new_data"></param>
    public void Serializer(dynamic new_data)
    {
        string output = Newtonsoft.Json.JsonConvert.SerializeObject(new_data, Newtonsoft.Json.Formatting.Indented);
        File.WriteAllText($@"{path}" + "output.json", output);
    }
    /// <summary>
    /// Ask name
    /// </summary>
    /// <returns></returns>
    public string Ask_user_name()
    {
        System.Console.WriteLine("Please enter your name");
        string name = Console.ReadLine();
        return name;
    }
    /// <summary>
    /// Ask amount
    /// </summary>
    /// <returns></returns>
    public int Ask_user_amount()
    {
        System.Console.WriteLine("Enter the amount:");
        int amount_withdraw = Int32.Parse(Console.ReadLine());
        return amount_withdraw;
    }
    /// <summary>
    /// Ask id
    /// </summary>
    /// <returns></returns>
    public int Ask_user_id()
    {
        System.Console.WriteLine("Please enter your id");
        int id = Int32.Parse(Console.ReadLine());
        return id;
    }
}