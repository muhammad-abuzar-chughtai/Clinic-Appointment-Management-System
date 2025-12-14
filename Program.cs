using Clinic_Appointment_Management_System.cs;
using System.ComponentModel.DataAnnotations;

Doctor[] ARR = new Doctor[6];

ARR[0] = new Doctor("Dr. Kashaf", 5883, ESpecialization.Surgeon, "8:00 AM - 10:00 AM");
ARR[1] = new Doctor("Dr. Hassan", 5881, ESpecialization.Physician, "10:00 AM - 12:00 PM");
ARR[2] = new Doctor("Dr. Hashmi", 5882, ESpecialization.Cardiologist, "12:00 PM - 2:00 PM");
ARR[3] = new Doctor("Dr. Fatima", 5886, ESpecialization.Dentist, "3:00 PM - 5:00 PM");
ARR[4] = new Doctor("Dr. Aleeha", 5885, ESpecialization.Dermatologist, "5:00 PM - 7:00 PM");
ARR[5] = new Doctor("Dr. Ayesha", 5884, ESpecialization.Gynecologist, "8:00 PM - 10:00 PM");



Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine("     **WELCOME TO THE CLINIC APPOINTMENT SYSTEM**");
Console.ForegroundColor = ConsoleColor.Yellow;
Console.WriteLine();
Console.Write("Enter The Name of Patient: ");
string patientname = Console.ReadLine();
int patientID = new Random().Next(5447, 6655);
Console.Clear();
Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine("     **APPOINTMENT SECTION**");
Console.WriteLine();
Console.ForegroundColor = ConsoleColor.Cyan;
Console.WriteLine($"Patient Name: {patientname}");
Console.WriteLine($"Patient ID: {patientID}");
Console.WriteLine();
Display();
Console.WriteLine("-----------------------------------------------------------------");
bool IsContinue = true;
Doctor dr = new Doctor();
do
{
    Console.ForegroundColor = ConsoleColor.White;
    Console.Write("Enter the name of Doctor: ");
    string doctor = Console.ReadLine();
    for (int i = 0; i < ARR.Length; i++)
    {
        if (ARR[i].Name == doctor)
        {
            dr = ARR[i];
        }
    }

    if (dr.Name == null)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Invalid....");
    }
    else
    {
        IsContinue = false;
    }
}
while (IsContinue);
Console.Clear();

Patient patient = new Patient(patientname, patientID, dr);
Console.ForegroundColor = ConsoleColor.Green;
ProcessingWait();
Console.Clear();
Console.WriteLine("     **APPOINTMENT CONFIRMED**");
Console.ForegroundColor = ConsoleColor.White;
Console.WriteLine("Thank You for your Appointment....");
patient.AppointmentScheduled();
Console.ForegroundColor = ConsoleColor.White;

void ProcessingWait()
{
    Console.Write("Processing.");
    Thread.Sleep(1000);
    Console.Write(".");
    Thread.Sleep(1000);
    Console.Write(".");
    Thread.Sleep(1000);
    Console.WriteLine(".");
}

void Display()
{
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("----------------|-----------------------|-----------------------|");
    Console.WriteLine("     Name\t|    Specialization\t|\tTimings\t\t|");
    Console.WriteLine("----------------|-----------------------|-----------------------|");
    foreach (var doctor in ARR)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        doctor.Display();
    }
}

