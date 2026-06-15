using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagementSystem1
{
    public abstract class HospitalMember
    {
        public int id;
        public string name;

       
    }

    public class Patient : HospitalMember
    {
        public uint age;
        private string contact;

        public void setcontact(string Contact)
        {
            contact = Contact;
        }
        public string getcontact()
        {
            return contact;
        }
        public void ViewDetails()
        {

            Console.WriteLine("Patient ID is:" + id);
            Console.WriteLine("patient Name is:" + name);
            if (age >= 100)
            {
                Console.WriteLine("Enter proper Age(less than 100)");
            }
            else
            {
                Console.WriteLine("Patient Age is:" + age);
            }
            Console.WriteLine("Patient Contact Number is:" + contact);
        }
       
    }

        public class Doctor : HospitalMember
        {
            public string Specialization;
            public void ViewSchedule()
            {

                Console.WriteLine("Doctor name is:" + name);
                Console.WriteLine(" Specailization is:" + Specialization + "Schedule");

            }
            public void Register()
            {
                Console.WriteLine("Patient Registration is Successfull");
            }
        }

        public class Appointment
        {
            public int AppointmentID;
            public Patient patient;
            public Doctor doctor;
            public DateTime AppointmentDate;

            public void ScheduleAppointment()
            {
                Console.WriteLine("Appointment Scheduled:");
                Console.WriteLine("Patient Name is:" + patient.name);
                Console.WriteLine("Doctor Name is:" + doctor.name);
                Console.WriteLine("Appointment Date:" + AppointmentDate);
            }

            public void CancelAppointment()
            {
                Console.WriteLine($"Appointment with ID {AppointmentID} has been cancelled");
            }
        }

        public interface IBilling
        {
            void GenerateBill();
            void PayBill();
        }

        partial class Inpatient : IBilling
        {
            public int BillID;
            public Patient patient;
            public double Amount;
            public int DaysAdmitted;
            public double RoomChargesPerDay;
            public string Status;

            public void GenerateBill()
            {
                Amount = DaysAdmitted * RoomChargesPerDay;
                Console.Write("Bill Generated For Patient:" + patient.name);
                Console.Write("With Amount:" + Amount);
            }

            public void PayBill()
            {
                Status = "PAID";
                Console.WriteLine($"Bill With ID{BillID} has been Paid");
            }
        }

        public class Outpatient : IBilling
        {
            public int BillID;
            public Patient patient;
            public double Amount;
            public double ConsulationFee;
            public string Status;

            public void GenerateBill()
            {
                Amount = ConsulationFee;
                Console.Write("Bill Generated for Patient:" + patient.name);
                Console.Write("With Amount:" + Amount);
            }

            public void PayBill()
            {
                Status = "Paid";
                Console.WriteLine($"Bill With ID{BillID} has been Paid");
            }

        }
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                //patient


                Patient p = new Patient();
                Console.WriteLine("Enter Patient ID:");
                p.id = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Enter Patient Name:");
                p.name = Console.ReadLine();
                Console.WriteLine("Enter Patient Age:");
                p.age = Convert.ToUInt32(Console.ReadLine());
                Console.WriteLine("Enter Contact Number:");
                string phno = Console.ReadLine();
               
                p.setcontact(phno);
                p.ViewDetails();
                //Doctor

                Doctor d = new Doctor(); 
                Console.WriteLine("\nEnter Doctor ID:");
                d.id = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Enter Doctor Name:"); 
                d.name = Console.ReadLine(); Console.WriteLine("Enter Doctor Specialization:"); 
                d.Specialization = Console.ReadLine();
                d.ViewSchedule();
                d.Register();

                //Appointment
                Appointment A = new Appointment();
                Console.WriteLine("Enter Appointment ID:");
                A.AppointmentID = Convert.ToInt32(Console.ReadLine());
                A.patient = p;
                A.doctor = d;
                Console.WriteLine("Enter Appointment Date:");
                A.AppointmentDate = DateTime.Now.AddMilliseconds(1);

                A.ScheduleAppointment();
                A.CancelAppointment();

                //Inpatient Bill
                Inpatient ip = new Inpatient();
                Console.WriteLine("Enter Bill ID:");
                ip.BillID = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Enter Days Admitted :");
                ip.DaysAdmitted = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Enter Appointment ID:");
                ip.RoomChargesPerDay = Convert.ToInt32(Console.ReadLine());
                ip.patient = p;
                ip.GenerateBill();
                ip.PayBill();

                //OutPatient Bill
                Outpatient op = new Outpatient();
                Console.WriteLine("Enter Bill ID:");
                op.BillID = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Enter Consulation Fee:");
                op.BillID = Convert.ToInt32(Console.ReadLine());
                op.patient = p;
                op.GenerateBill();
                op.PayBill();
            }
            catch (Exception e)
            {
                Console.WriteLine("Error:" + e.Message);
            }
        }
    }
}
