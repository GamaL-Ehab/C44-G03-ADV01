using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo
{
    public class Employee : IEquatable<Employee> , IComparable<Employee>
    {
        public Employee(int id, string name, decimal salary)
        {
            Id = id;
            Name = name;
            Salary = salary;
        }

        public int Id { get; set; }

        public string Name { get; set; }

        public decimal Salary { get; set; }

        public bool Equals(Employee? employee)
        {
            if (employee is not null)
                return employee.Id == Id && employee.Name == Name && employee.Salary == Salary;
            else
                return false;
        }

        public override string ToString()
        {
            return $"ID => {Id}, Name => {Name}, Salary => {Salary}";
        }

        public override bool Equals(object? obj)
        {
            #region Unsafe Casting - Explicit Casting
            //Employee employee = (Employee)obj;
            //if (employee != null)
            //    return employee.Id == Id && employee.Name == Name && employee.Salary == Salary;
            //else
            //    return false;
            #endregion

            #region Safe Way - Is Operator
            //if (obj is Employee employee)
            //    return employee.Id == Id && employee.Name == Name && employee.Salary == Salary;
            //else
            //    return false;
            #endregion

            #region Safe Way - as Operator
            Employee? employee = obj as Employee;
            if (employee is not null)
                return employee.Id == Id && employee.Name == Name && employee.Salary == Salary;
            else
                return false;
            #endregion
        }

        public int CompareTo(Employee? employee)
        {
            if (employee is not null)
                return 1;
            else
                return Salary.CompareTo(employee.Salary);
        }
    }
}
