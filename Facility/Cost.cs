using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NamespacesAndProperties.Facility
{
    internal class Cost
    {
        //a smart variable = a property
        //property is a variable that you can access like a method
        // this is a property
        public decimal MonthlyRent{ get; set; } 

        //constructor
        public Cost(decimal monthlyRent)
        {
            MonthlyRent = monthlyRent; //behind the scenes, a setter is being called
        }
    }
}
