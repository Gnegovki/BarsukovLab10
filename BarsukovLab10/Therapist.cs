using System;
using System.Numerics;

namespace BarsukovLab10
{
    public class Therapist : Doctor
    {
        public Therapist() : base() { }

        public Therapist(int doctorId, string firstName, string lastName)
            : base(doctorId, firstName, lastName)
        {
            Specialization = "Терапевт";
        }

        public override void ExaminePatient(Patient patient)
        {
            Console.WriteLine($"\nВрач-терапевт {LastName} {FirstName} проводит осмотр пациента {patient.LastName} {patient.FirstName}");
            Console.WriteLine("рекомендации терапевта:");
            Console.WriteLine("Сдайте общий анализ крови и мочи");
            Console.WriteLine("Пройдите флюорографическое обследование");
            Console.WriteLine("При повышении температуры принимайте жаропонижающие");
            Console.WriteLine("Пейте больше теплой жидкости");
            Console.WriteLine("При ухудшении состояния немедленно обратитесь к врачу");
        }
    }
}