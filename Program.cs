// See https://aka.ms/new-console-template for more information
using System;

    Console.WriteLine("Hello, Bank users!");
    System.Console.WriteLine("To choose your option below. press 1-6: \n 1 is for deposit \n 2 is for withdraw \n 3 is for create account \n 4 is for delete account \n 5 is get a loan");

BankAccount bankAcc = new BankAccount();
//Data data = new Data("Bebe",90,1,"debit");
//System.Console.WriteLine(data.Name);

bankAcc.Transaction();
//bankAcc.Transaction();

