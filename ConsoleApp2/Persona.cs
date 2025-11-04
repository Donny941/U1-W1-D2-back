using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    public class Persona
    {

        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int Age { get; set; }



        //Costruttore
        public Persona(string firstname, string lastname, int age)
        {
            FirstName = firstname;
            LastName = lastname;
            Age = age;
        }

        public string GetFirstName()
        {
            return FirstName;
        }
        public string GetLastName()
        {
            return LastName;
        }
        public int GetAge()
        {
            return Age;
        }
       public string GetDetails()
       {
            return $"Name:{FirstName},Lastname:{LastName},Age:{Age}";
        }
    }
}
