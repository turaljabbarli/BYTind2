using System;
using System.Collections.Generic;

namespace DesignPattern.Adapter
{
    public class EmployeeAdapter : ITarget
    {
        private readonly BillingSystem thirdPartyBillingSystem = new();

        public void ProcessCompanySalary(string[,] employeesArray)
        {
            List<Employee> employeeList = new List<Employee>();

            
            for (int i = 0; i < employeesArray.GetLength(0); i++)
            {
       
                int id = int.Parse(employeesArray[i, 0]);
                string name = employeesArray[i, 1];
                string designation = employeesArray[i, 2];
                decimal salary = decimal.Parse(employeesArray[i, 3]);

                employeeList.Add(new Employee(id, name, designation, salary));
            }

            Console.WriteLine("Adapter converted Array to List. Sending to Billing System...");

          
            thirdPartyBillingSystem.ProcessSalary(employeeList);
        }
    }
}