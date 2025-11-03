using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using static System.Console;
using System.Collections;
using System.IO;
using System.Threading.Tasks;

namespace Prac12_REAttempt
{
    internal class PopulationList
    {
        ArrayList List;

        public PopulationList()
        {
            List = new ArrayList();
            ReadData();
        }
        public void AddPerson(Person newPerson, IndexList indexList)
        {
            List.Add(newPerson);
            string ID = newPerson.getIDNumber();
            Index NewIndex = new Index(ID, List.Count - 1);
            indexList.AddIndex(NewIndex);
        }
        public Person GetPerson(int pos)
        {
            pos--;
            if ((pos >= 0) && (pos <= List.Count - 1))
            return (Person)List[pos];
            else
                return null;
        }
        public void BuildIndex(IndexList indexList)
        {
            for(int i = 0; i < List.Count; i++)
            {
                Person CurrentPerson = (Person)List[i];
                string ID = CurrentPerson.getIDNumber();
                Index NewIndex = new Index(ID, i);
                indexList.AddIndex(NewIndex);
            }
            indexList.SortInsertionIDNum();
        }
        public void DisplayAll()
        {
            for(int i = 0; i < List.Count; i++)
            {
                Person CurrentPerson = (Person)List[i];
                CurrentPerson.DisplayDetails();
            }
        }
        private void ReadData()
        {
            const char DELIM = ',';
            string IDNumber;
            string Surname;
            string Name;
            string Address;
            string Phone;
            string DateOfBirth;
            string inputline;
            string[] fields;

            StreamReader SR = new StreamReader("PopulationData.txt");
            inputline = SR.ReadLine();

            while(inputline != null)
            {
                fields = inputline.Split(DELIM);
                IDNumber = fields[0];
                Surname = fields[1];
                Name = fields[2];
                Address = fields[3];
                Phone = fields[4];
                DateOfBirth = fields[5];

                Person CurrentPerson = new Person(IDNumber, Surname, Name, Address, Phone, DateOfBirth);
                List.Add(CurrentPerson);

                inputline = SR.ReadLine();
            }
            SR.Close();
        }
        private void WriteData()
        {
            StreamWriter SW = new StreamWriter("OutputPopulationData.txt");

            for(int i = 0; i < List.Count; i++)
            {
                Person CurrentPerson = (Person)List[i];
                SW.Write(CurrentPerson.getIDNumber() + ",");
                SW.Write(CurrentPerson.getSurname() + ",");
                SW.Write(CurrentPerson.getName() + ",");
                SW.Write(CurrentPerson.getAddress() + ",");
                SW.Write(CurrentPerson.getPhone() + ",");
                SW.WriteLine(CurrentPerson.getDateOfBirth());
            }
            SW.Close();
        }
        public void Close()
        {
            WriteData();
        }
    }
}
