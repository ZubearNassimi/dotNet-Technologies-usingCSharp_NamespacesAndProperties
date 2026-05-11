using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NamespacesAndProperties.Team
{
    internal class Cost
    {   
        //automatic properties
        public decimal MonthlyWages { get; set; }

        public decimal MonthlySupplies { get; set; }

        //constructor
        public Cost(decimal monthlyWages, decimal supplies) 
        {   
            //calling setters values of the 2 above properties
            MonthlyWages = monthlyWages;
            MonthlySupplies = supplies;
        }
    }
}
