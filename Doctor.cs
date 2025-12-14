using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic_Appointment_Management_System.cs
{
    public class Doctor
    {
        public string Name { get; set; }
        public int ID { get; set; }
        public string Timings { get; set; }
        public ESpecialization Specialization { get; set; }
        public Doctor() { }
        public Doctor(string name, int id, ESpecialization specialization, string timings) 
        {
            Name = name;
            ID = id;
            Specialization = specialization;
            Timings = timings;
        }

        public void Display()
        {
            Console.WriteLine($"{Name}\t| {Specialization}\t\t| {Timings}\t|");
        }
    }
}
