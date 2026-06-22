// See https://aka.ms/new-console-template for more information
using System;
using Newtonsoft.Json;

    Console.WriteLine("Hello, Bank users!");
    System.Console.WriteLine("To choose your option below. press 1-6: \n 1 is for deposit \n 2 is for withdraw \n 3 is for create account \n 4 is for delete account \n 5 is get a loan");

BankAccount bankAcc = new BankAccount();
Data data = new Data("Babe",90,1,"debit");
//System.Console.WriteLine(data.Name);

string path = "/home/finndanger/MyBankAcc/";
//Ask banking options
bankAcc.Transaction();
string json = JsonConvert.SerializeObject(data);

System.Console.WriteLine(json);
//Add data and overwritten everything in it
//System.IO.File.WriteAllText(path + "output.json", json);
//Add data without overwritten
//System.IO.File.AppendAllText(path + "output.json", json);

string contents = System.IO.File.ReadAllText($@"{path}" + "output.json");
//access to the content
Data data1 = JsonConvert.DeserializeObject<Data>(contents);
//Serialize data from class
//Read all the data from the file
//access to the first line of json file
//System.Console.WriteLine(contents[0]);

System.Console.WriteLine(data1.Name);

