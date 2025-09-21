using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace OOP
{
    internal class Car
    {

        public static int NumberOfCars = 0;

        //member varible 
        private string _model = "";
        private string _brand = "";

        private bool _isLuxery = false;

        //public string   Model     { get; set; }
        //property        prop tab    gateway protector of memeber varibles 
        public string Model { get => _model; set => _model = value; }
        
        public string Brand 
        {
            get
            {
                if (_isLuxery)
                {
                    return $"{_brand} - Luxury edition ";
                }
                else
                {
                    return _brand ;
                }
            }

            set {
                if (string.IsNullOrEmpty(value))
                {
                    Console.WriteLine("you entered nothing");
                    _brand = "Default Value";
                }
                else
                {
                    _brand = value; 
                }

            }
        }
        
        public bool IsLuxery { get => _isLuxery; set => _isLuxery = value; }


        //Consturctor 
        public Car(string model, string brand, bool luxery)
        {
            NumberOfCars++;
            Model = model;
            Brand = brand;
            Console.WriteLine($"new {brand} iniziated of model {_model}");
            IsLuxery = luxery;
        }

        //Methods
        public void Drive()
        {
            Console.WriteLine($"{Model} is Driving");
        }

    }
}
