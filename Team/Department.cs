using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NamespacesAndProperties.Team
{
    internal class Department
    {
        //automatic properties
        public String Name { get; set; }

        // we can also specify the access level of our set
        public float RentPercentage { get; private set; }

        //constructor
        public Department(string name, float rentPercentage) 
        {
            //calling setter values of the 2 above properties
            Name = name;
            RentPercentage = rentPercentage;
        }
    }
}
