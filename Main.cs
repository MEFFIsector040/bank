using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using bank;

class Program
{

    static void Main(string[] args)
    {

        Bank eBank = new Bank();
        
        while (true)
        {

            Console.WriteLine("1.Put money");
            Console.WriteLine("2.Get money");
            Console.WriteLine("3.Print money");
            Console.WriteLine("4.EXIT");
            Console.Write("->|");
            int choice = int.Parse(Console.ReadLine());

            switch (choice)
            {

                case 1:
                    {

                        Console.Write("Enter count of money: ");
                        int put_money = int.Parse(Console.ReadLine());
                        eBank.PutMoney(put_money);
                        break;

                    }
                case 2:
                    {

                        Console.Write("Enter count get money: ");
                        int get_money = int.Parse(Console.ReadLine());
                        while (eBank.Balance - get_money < 0)
                        {
                            Console.WriteLine("Low money limit! Try again");
                            Console.Write("Enter count get money: ");
                            get_money = int.Parse(Console.ReadLine());
                        }
                        eBank.GetMoney(get_money);
                        break;

                    }
                case 3:
                    {

                        eBank.PrintMoney();
                        break;

                    }
                case 4:
                    {
                        return;
                    }
                default:
                    {
                        break;
                    }
            }

        }

    }

}
