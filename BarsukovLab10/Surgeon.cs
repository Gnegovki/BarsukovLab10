using System;
using System.Numerics;

namespace BarsukovLab10
{
    public class Surgeon : Doctor
    {
        public Surgeon() : base() { }

        public Surgeon(int doctorId, string firstName, string lastName)
            : base(doctorId, firstName, lastName)
        {
            Specialization = "Хирург";
        }

        public override void ExaminePatient(Patient patient)
        {
            Console.WriteLine($"\nВрач-хирург {LastName} {FirstName} проводит осмотр пациента {patient.LastName} {patient.FirstName}");
            Console.WriteLine("рекомендации хирурга:");
            Console.WriteLine("Необходимо провести предоперационное обследование");
            Console.WriteLine("За 12 часов до операции ничего не есть и не пить");
            Console.WriteLine("После операции соблюдать постельный режим");
            Console.WriteLine("Своевременно обрабатывайте послеоперационную рану");
            Console.WriteLine("Сообщите врачу о любых необычных симптомах");
        }
    }
}