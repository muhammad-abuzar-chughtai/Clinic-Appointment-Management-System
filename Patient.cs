using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic_Appointment_Management_System.cs
{
    public class Patient
    {
        public string Name { get; set; }
        public int ID { get; set; }
        public Doctor Dr { get; set; }
        public Patient(string name, int id, Doctor dr) 
        {
            Name = name;
            ID = id;
            Dr = dr;
        }

        public void AppointmentScheduled()
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"Patient Name: {Name}");
            Console.WriteLine($"Patient Id: {ID}");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"Date: {DateTime.Now.AddDays(3).ToString("dd-MMM yyyy")}");
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("----------------|-----------------------|-----------------------|");
            Console.WriteLine("     Name\t|    Specialization\t|\tTimings\t\t|");
            Console.WriteLine("----------------|-----------------------|-----------------------|");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Dr.Display();
        }
    }
}

