using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NamespacesAndProperties.Facility; //we added this
using NamespacesAndProperties.Team; //and this

namespace NamespacesAndProperties
{   
    //Notice the 2 folders: Facility and Team
    internal class budget
    {
        static void Main(string[] args)
        {
            //creating variables
            const decimal MONTHLY_RENT = 10000m;
            const decimal MONTHLY_WAGES = 24000m;
            const decimal SUPPLIES = 3000m;
            const float RENT_RATIO = 25.0f;

            //creating instance
            //the Cost in Cost(MONTHLY_RENT) is the constructor of class Cost!
            Facility.Cost facilityMonthlyCost = new Facility.Cost(MONTHLY_RENT);

            Department dept = new Department("Sales", RENT_RATIO);

            Team.Cost deptMonthlyCost = new Team.Cost(MONTHLY_WAGES, SUPPLIES);

            // Calling method and inserting above variables
            ShowMonthlyCosts(facilityMonthlyCost, dept, deptMonthlyCost);

            Console.Read();
        }

        //creating method that takes 3 parameters
        //this allows us to call on any property of those 3 classes
        //facilityCost, dept, and departmentCost are parameters and you can name it anything
        static void ShowMonthlyCosts(Facility.Cost facilityCost, Department dept, Team.Cost departmentCost) 
        {
            //remember property is a variable that you can access like a method
            //we are using name property to print a string.
            //first we created instances of the class to which we passed actual values
            //second we passed those instances/variables to the method
            //third the method calls on the property
            //which is in a different class with a constructor containing a setter
            //the setter will set the values we inserted in the variables into
            //the constructor which will set those values to the property
            //and thus the property is returned with its value.
            Console.WriteLine("Department Monthly Charges: " + dept.Name);

            //Monthly Rent here is a property, you can tell because it does not have brackets
            //casting dept.RentPercentage to a decimal
            decimal monthlyCharge = ((decimal)dept.RentPercentage / 100m) * facilityCost.MonthlyRent;

            Console.WriteLine("billing charges: " + monthlyCharge.ToString("C"));

            Console.WriteLine("wages " + departmentCost.MonthlyWages.ToString("C"));
            Console.WriteLine("supplies " + departmentCost.MonthlySupplies.ToString("C"));

        }
    }
}
