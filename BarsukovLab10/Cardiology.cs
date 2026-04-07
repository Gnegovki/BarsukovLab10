using System.Text;


namespace BarsukovLab10
{
    public class Cardiology : Department
    {
        private int echocardiographCount;
        private bool hasCathLab;

        public Cardiology() : base()
        {
            this.echocardiographCount = 2;
            this.hasCathLab = true;
        }

        public Cardiology(int departmentId) : base(departmentId)
        {
            this.echocardiographCount = 2;
            this.hasCathLab = true;
        }

        public Cardiology(int departmentId, string name) : base(departmentId, name)
        {
            this.echocardiographCount = 2;
            this.hasCathLab = true;
        }

        public Cardiology(int departmentId, string name, Doctor headOfDepartment)
            : base(departmentId, name, headOfDepartment)
        {
            this.echocardiographCount = 2;
            this.hasCathLab = true;
        }

        public int EchocardiographCount
        {
            get { return echocardiographCount; }
            set { echocardiographCount = value; }
        }

        public bool HasCathLab
        {
            get { return hasCathLab; }
            set { hasCathLab = value; }
        }

        public override string GetDepartmentReport()
        {
            StringBuilder report = new StringBuilder();
            report.AppendLine($"Отчет по отделению {name}");
            report.AppendLine($"ID отделения: {departmentId}");
            report.AppendLine($"Заведующий: {headOfDepartment?.LastName ?? "Не назначен"}");
            report.AppendLine($"Количество врачей: {doctors.Count}");
            int bedCount = (beds != null) ? beds.Length : 0;
            report.AppendLine($"Свободных коек: {GetAvailableBeds()}/{bedCount}");
            return report.ToString();
        }

        public override void SpecializedFunctionality()
        {
            Console.WriteLine("\nРекомендации по профилактике сердечных заболеваний");
            Console.WriteLine("Регулярно измеряйте артериальное давление");
            Console.WriteLine("Соблюдайте диету с низким содержанием холестерина");
            Console.WriteLine("Занимайтесь физической активностью не менее 30 минут в день");
            Console.WriteLine("Откажитесь от курения и ограничьте употребление алкоголя");
            Console.WriteLine("Проходите ежегодный ЭКГ-скрининг");
        }

        public void PerformEchocardiogram(Patient patient)
        {
            Console.WriteLine($"Пациенту {patient.LastName} {patient.FirstName} проведена эхокардиография");
            NotifyDoctors($"Проведена эхокардиография пациенту {patient.LastName} {patient.FirstName}");
        }
    }
}