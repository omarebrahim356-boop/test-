using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Patient
    {
        public enum Gender
        {
            Male,
            Female
        }
        public int counter { get; private set; } = 1;
        string name = "";
        int age;
        int id;
        Gender gender;
        public Patient(string name, int age, Gender gender)
        {
            this.name = name;
            this.age = age;
            id = counter;
            counter++;
        }
        public static void addPatient(Patient p)
        {
            if (!Directory.Exists("Patient Data"))
            {
                Directory.CreateDirectory("Patient Data");
            }
            using (StreamWriter sw = new StreamWriter($@"Patient Data/{p.id}", true))
            {
                if (!File.Exists(p.id.ToString())) { sw.WriteLine(p); }
                else throw new Exception("HE'S REGESTERED ALLREADY");
            }

        }
        public override string ToString()
        {
            return $"{name} | {id} | {gender}";
        }

    }
}
