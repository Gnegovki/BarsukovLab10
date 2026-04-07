namespace BarsukovLab10
{
    public class Cardiologist : Doctor
    {
        public Cardiologist() : base() { }

        public Cardiologist(int doctorId, string firstName, string lastName)
            : base(doctorId, firstName, lastName)
        {
            Specialization = "Кардиолог";
        }

        public override void ExaminePatient(Patient patient)
        {
            Console.WriteLine($"\nВрач-кардиолог {LastName} {FirstName} проводит осмотр пациента {patient.LastName} {patient.FirstName}");
            Console.WriteLine("Рекомендации кардиолога:");
            Console.WriteLine("Измерьте артериальное давление и пульс");
            Console.WriteLine("Сделайте ЭКГ для оценки работы сердца");
            Console.WriteLine("При болях в области сердца немедленно обратитесь к врачу");
            Console.WriteLine("Ограничьте потребление соли и жирной пищи");
            Console.WriteLine("Регулярно принимайте назначенные кардиопрепараты");
        }
    }
}