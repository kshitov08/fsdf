using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pr14_3_5_Shitov
{
    public class Person
    {
        private string surname;
        private string name;
        private string otchestvo;
        private int age;
        private int ves;
        /*public Person(string surname, string name, string otchestvo, int age, int ves)
        {
            this.surname = surname;
            this.name = name;
            this.otchestvo = otchestvo;
            this.age = age;
            this.ves = ves;
        }*/
        public string Surname { get { return surname; }}
        public string Name { get { return name; } }
        public string Otchestvo { get { return otchestvo; } }
        public int Age { get { return age; }}
        public int Ves { get { return ves; }}


        public void SetSurname(string value){surname = value;}
        public void SetName(string value) {name = value; }
        public void SetOtchestvo(string value) { otchestvo = value; }
        public void SetAge(int value) { age = value; }
        public void SetVes(int value) { ves = value; }

    }
}
