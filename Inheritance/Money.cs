using System;
using System.Collections.Generic;
using System.Text;

namespace Inheritance
{
    internal class Money
    {
        private int _IntegerPart {  get; set; }
        private int _Kopek {  get; set; }


        public Money(int IntegerPart, int Kopek)
        {
            _IntegerPart = IntegerPart;
            _Kopek = Kopek;
        }
        public void SetValues(int integerPart, int kopek)
        {
            int totalKopeks = integerPart * 100 + kopek;
            if (totalKopeks < 0)
            {
                totalKopeks = 0;
            }

            _IntegerPart = totalKopeks / 100;
            _Kopek = totalKopeks % 100;
        }
        public int GetTotalKopeks()
        {
            return _IntegerPart * 100 + _Kopek;
        }
        public void Print()
        {
            Console.WriteLine($"{_IntegerPart},{_Kopek}");
        }
    }
    internal class Product : Money
    {
        string _Name { get; set; }

        Product(string name, int integerPart, int kopekPart ): base(integerPart, kopekPart)
        {
            _Name = name;
        }

        public void Decrease(int integerPart, int kopek)
        {
            int currentTotalKopeks = GetTotalKopeks();
            int decreaseTotalKopeks = integerPart * 100 + kopek;
            int newTotalKopeks = currentTotalKopeks - decreaseTotalKopeks;

            if (newTotalKopeks < 0)
            {
                newTotalKopeks = 0;
            }

            SetValues(newTotalKopeks / 100, newTotalKopeks % 100);
        }
        public void PrintProduct()
        {
            Console.Write($"{_Name}: ");
            Print();
        }
    }


}
