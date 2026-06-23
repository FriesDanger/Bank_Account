// See https://aka.ms/new-console-template for more information
using System;
using Newtonsoft.Json;
using System.Text.Json;
using System.Xml.Serialization;
using Newtonsoft.Json.Linq;

    Console.WriteLine("Hello, Bank users!");

BankAccount bankAcc = new BankAccount();

bankAcc.Transaction();
Data data = new Data("Babe",90,1000000,"debit");
data.Amount = 100000000;
System.Console.WriteLine(data.Amount);

//string path = "/home/finndanger/MyBankAcc/";
//Ask banking options
//string json = JsonConvert.SerializeObject(data);

//Add data and overwritten everything in it
//System.IO.File.WriteAllText(path + "output.json", json);
//Add data without overwritten


//System.IO.File.AppendAllText(path + "output.json", ",");
//System.IO.File.AppendAllText(path + "output.json", json);
//System.IO.File.AppendAllText(path + "output.json", json);

//System.Console.WriteLine(new_data.Amount);
//access to the content
//Serialize data from class
//Read all the data from the file
//access to the first line of json file

/*
string contents = System.IO.File.ReadAllText($@"{path}" + "output.json");

dynamic new_data = JsonConvert.DeserializeObject<Data[]>(contents);

foreach(var item in new_data)
{
    if(item.Name == "Finn")
    {
        item.Amount = 999231;
    }
    System.Console.WriteLine($"{item.Name} + {item.Amount} + {item.Id}");
}
 
string output = Newtonsoft.Json.JsonConvert.SerializeObject(new_data, Newtonsoft.Json.Formatting.Indented);
File.WriteAllText($@"{path}" + "output.json", output);
*/