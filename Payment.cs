using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsercizioVerifica
{
    public class Payment
    {
        public bool IsPayed { get; set; }
        public double Amount { get; set; }
        public double Rest { get; set; }
        public bool ThereIsRest { get; set; }
        

        public Payment()
        { 
            IsPayed = false;
            Amount = 0;
            Rest = 0;
            ThereIsRest = false;
        }

        public void PaymentCommand(DrinkC drink)
        {
            IsPayed = false;
            Rest = 0;
            Console.WriteLine($"The price of the drink is: {drink.Price}");
            double insertedMoney = 0;
            while (!IsPayed)
            {
                Console.WriteLine("Please insert money:");
                var k = Console.ReadLine();
                double money = Convert.ToDouble(k);
                insertedMoney += money;
                if (money >= drink.Price)
                {
                    IsPayed = true;
                    Amount = money;
                    Rest = money - drink.Price;
                    Amount = money - Rest;
                    if (Rest > 0)
                    {
                        ThereIsRest = true;
                        Console.WriteLine($"Payment successful. Your change is: {Rest}");
                    }
                    else
                    {
                        Console.WriteLine("Payment successful. No change.");
                    }
                }
            }
            
        }

        
    }
}
