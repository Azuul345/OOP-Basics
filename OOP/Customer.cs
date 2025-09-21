namespace OOP
{
    internal class Customer
    {
        //Static field to hold the next ID avalible
        private static int nextId = 0;

        private readonly int _id;

        //backing field for write only propperty
        private string _password;
        
        //write only property
        public string Password 
        {  
            set
            {
                _password = value;
            }
                
        }


        //Read only property 
        public int Id 
        {
            get 
            {
                return _id;
            } 
        }

        //properties
        public string Name {  get; set; }
        public string Address { get; set; }
        public string CustomerNumber { get; set; }


        public Customer()
        {
            _id = nextId++;
            Name = "No Name";
            Address = "No Adress";
            CustomerNumber = "No Number";
        }

        //Custum contructor
        public Customer(string name, string adress, string number)
        {
            _id = nextId++;
            Name = name;
            Address = adress;
            CustomerNumber = number;
            
        }

        //default parameter in adress 
        public Customer(string name, string adress = "na")
        {
            _id = nextId++;
            Name = name;
        }

        //default parameters in number
        public void SetDetails(string name, string adress, string number = "NA")
        {
            Name = name;
            Address = adress;
            CustomerNumber = number;
        }

        public void GetDetails()
        {
            Console.WriteLine($"Details about customer - Name: {Name} ID: {_id}");
        }


    }
}
