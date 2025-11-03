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
    internal class IndexList
    {
        ArrayList List;
        int SortedState = 0;
        public IndexList()
        {
            List = new ArrayList();
        }
        public void AddIndex(Index NewIndex)
        {
            if (SortedState == 0)
                List.Add(NewIndex);
            else
            {
                int Last = List.Count - 1;
                InsertSorted(NewIndex, Last);
            }
            
        }
        public int FindIndex(string wanted)
        {
            return BinarySearch(wanted) + 1;
        }
        public int Count()
        {
            return List.Count;
        }
        public Index GetIndex(int pos)
        {
            pos--;
            if((pos >= 0) && (pos <= List.Count - 1))
                return (Index)List[pos];
            else
                return null;
        }
        private int BinarySearch(String wanted)
        {
            int First = 0;
            int Last = List.Count - 1;

            while (First <= Last)
            {
                int Mid = (First + Last) / 2;
                Index CurrentPerson = (Index)List[Mid];

                if (CurrentPerson.getIDNumber().Equals(wanted))
                    return Mid;
                else
                    if (CurrentPerson.getIDNumber().CompareTo(wanted) < 0)
                    Last = Mid - 1;
                else
                    First = Mid + 1;
            }
            return -1;
        }
        public void InsertSorted(Index NewOne, int Last)
        {
            int CurPos = Last;
            Index CurrentOne = (Index)List[CurPos];

            while((CurPos != -1) && (NewOne.getIDNumber().CompareTo(CurrentOne.getIDNumber()) < 0))
            {
                CurPos--;
                if (CurPos != -1)
                    CurrentOne = (Index)List[CurPos];
            }
            List.Insert(CurPos + 1, NewOne);
        }
        private void InsertionSortAscIDNum()
        {
            for(int pass = 1; pass < List.Count; pass++)
            {
                Index NewOne = (Index)List[pass];
                int CurPos = pass - 1;
                Index CurrentOne = (Index)List[CurPos];

                while((CurPos != -1) && (NewOne.getIDNumber().CompareTo(CurrentOne.getIDNumber()) < 0))
                {
                    CurPos--;
                    if (CurPos != -1)
                        CurrentOne = (Index)List[CurPos];
                }
                List.RemoveAt(pass);
                List.Insert(CurPos + 1, NewOne);
            }
        }
        public void SortInsertionIDNum()
        {
            InsertionSortAscIDNum();
            SortedState = 1;
        }
        public void DisplayAllObjects()
        {
            for(int i = 0; i < List.Count; i++)
            {
                Index CurrentPerson = (Index)List[i];
                CurrentPerson.DisplayObjects();
            }
        }
    }
}
