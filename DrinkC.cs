using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsercizioVerifica
{
    public class DrinkC
    {
        public string Name { get; set; }
        public bool TypeOfDrink { get; set; }
        public int Temperature { get; set; }
        public double Price { get; set; }

        private const int MinTemperature = 6;
        private const int MaxTemperature = 60;
        private const int NormalTemperature = 25;

        public DrinkC(string name, bool typeOfDrink,  double price)
        {
            Name = name;
            TypeOfDrink = typeOfDrink;
            Temperature = NormalTemperature;
            if (price > 0)
            {
                Price = price;
            }
            else
            {
                throw new ArgumentException("Il prezzo deve essere maggiore di zero.");
            }
        }

        public void SetTemperature(int temperature)
        {
            if (temperature < MinTemperature || temperature > MaxTemperature)
            {
                throw new ArgumentOutOfRangeException(nameof(temperature), $"La temperatura deve essere compresa tra {MinTemperature}°C e {MaxTemperature}°C.");
            }
            Temperature = temperature;
        }
    }
}
