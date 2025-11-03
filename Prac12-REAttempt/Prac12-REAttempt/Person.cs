using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using static System.Console;
using System.Threading.Tasks;

namespace Prac12_REAttempt
{
    internal class Person
    {
        string IDNumber;
        string Surname;
        string Name;
        string Address;
        string Phone;
        string DateOfBirth;

        public Person(string IDNumber, string Surname, string Name, string Address, string Phone, string DateOfBirth)
        {
            this.IDNumber = IDNumber;
            this.Surname = Surname;
            this.Name = Name;
            this.Address = Address;
            this.Phone = Phone;
            this.DateOfBirth = DateOfBirth;
        }
        public string getIDNumber()
        {
            return IDNumber;
        }
        public string getSurname()
        {
            return Surname;
        }
        public string getName()
        {
            return Name;
        }
        public string getAddress()
        {
            return Address;
        }
        public void setAddress(string Address)
        {
            this.Address = Address;
        }
        public string getPhone()
        {
            return Phone;
        }
        public string getDateOfBirth()
        {
            return DateOfBirth;
        }
        public void DisplayDetails()
        {
            WriteLine("ID Number: {0}, Surname: {1}, Name: {2}, Address: {3}, Phone Number: {4}, Date of Birth: {5}", IDNumber, Surname, Name, Address, Phone, DateOfBirth);
        }
    }
}
