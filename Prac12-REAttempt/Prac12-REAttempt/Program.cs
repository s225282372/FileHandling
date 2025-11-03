using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using static System.Console;
using System.Threading.Tasks;

namespace Prac12_REAttempt
{
    internal class Program
    {
        static void Main(string[] args)
        {
            PopulationList population = new PopulationList();
            IndexList indexList = new IndexList();

            //BuildIndex...
            population.BuildIndex(indexList);
            //
            int choice = DisplayOptions();

            while(choice != 5)
            {
                switch(choice)
                {
                    case 1:
                        AddPerson(population, indexList);
                        WriteLine();
                        break;
                    case 2:
                        DisplayPersonDetails(population, indexList);
                        WriteLine();
                        break;
                    case 3:
                        UpdateAddress(population, indexList);
                        WriteLine();
                        break;
                    case 4:
                        population.DisplayAll();
                        WriteLine();
                        break;
                    default:
                        break;
                }
            }
            population.Close();
            WriteLine("Data has succesfully been written to your file");
            ReadLine();
        }
        static int DisplayOptions()
        {
            WriteLine("Choose one of the following options: ");
            WriteLine("1. Add a person");
            WriteLine("2. Display person details");
            WriteLine("3. Update Address");
            WriteLine("4. Display Population list");
            WriteLine("5. Save data and quit");
            Write("Choice: ");
            int choice = int.Parse(ReadLine());

            return choice;
        }
        static void AddPerson(PopulationList population, IndexList indexList)
        {
            Write("Enter the ID Number: ");
            string ID = ReadLine();
            Write("Enter the Surname: ");
            string surname = ReadLine();
            Write("Enter the Name: ");
            string name = ReadLine();
            Write("Enter the Address: ");
            string address = ReadLine();
            Write("Enter the Phone: ");
            string phone = ReadLine();
            Write("Enter the Date of Birth: ");
            string DOB = ReadLine();

            Person NewPerson = new Person(ID, surname, name, address, phone, DOB);
            population.AddPerson(NewPerson, indexList);
            WriteLine("New Person successfully added!");
        }
        static void UpdateAddress(PopulationList population, IndexList indexList)
        {
            Write("Enter the ID Number: ");
            string ID = ReadLine();

            int pos = indexList.FindIndex(ID);

            if (pos != -1)
            {
                Index CurrentIndex = indexList.GetIndex(pos);
                int ActualPosition = CurrentIndex.getPosition();
                Person CurrentPerson = population.GetPerson(ActualPosition + 1);
                Write("Enter the new Address: ");
                string newAddress = ReadLine();
                CurrentPerson.setAddress(newAddress);
                WriteLine("Address has successfully been set!");
            }
            else
                WriteLine("Person does not exist!");
        }
        static void DisplayPersonDetails(PopulationList population, IndexList indexList)
        {
            Write("Enter the ID Number: ");
            string ID = ReadLine();

            int pos = indexList.FindIndex(ID);

            if (pos == 0)
                WriteLine("Person does not exist!");
            else
            {
                Index CurrentIndex = indexList.GetIndex(pos);
                int ActualPosition = CurrentIndex.getPosition();
                Person CurrentPerson = population.GetPerson(ActualPosition + 1);
                CurrentPerson.DisplayDetails();
                WriteLine("The person is at position {0} in the list", ActualPosition + 1);
            }
        }
    }
}
