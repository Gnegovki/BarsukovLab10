
using System.Text;


namespace BarsukovLab10
{
    public class Therapeutic : Department
    {
        private int therapyRooms;
        private bool hasDayHospital;

        public Therapeutic() : base()
        {
            this.therapyRooms = 5;
            this.hasDayHospital = true;
        }

        public Therapeutic(int departmentId) : base(departmentId)
        {
            this.therapyRooms = 5;
            this.hasDayHospital = true;
        }

        public Therapeutic(int departmentId, string name) : base(departmentId, name)
        {
            this.therapyRooms = 5;
            this.hasDayHospital = true;
        }

        public Therapeutic(int departmentId, string name, Doctor headOfDepartment)
            : base(departmentId, name, headOfDepartment)
        {
            this.therapyRooms = 5;
            this.hasDayHospital = true;
        }

        public int TherapyRooms
        {
            get { return therapyRooms; }
            set { therapyRooms = value; }
        }

        public bool HasDayHospital
        {
            get { return hasDayHospital; }
            set { hasDayHospital = value; }
        }

        public int GetAvailableTherapyRooms()
        {
            return therapyRooms;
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
            report.AppendLine($"Количество терапевтических кабинетов: {therapyRooms}");
            report.AppendLine($"Наличие дневного стационара: {(hasDayHospital ? "Да" : "Нет")}");
            return report.ToString();
        }

        public override void SpecializedFunctionality()
        {
            Console.WriteLine("\nТерапевтическое отделение: Профилактика и лечение");
            Console.WriteLine("1. Провести первичный осмотр пациента");
            Console.WriteLine("2. Назначить необходимые лабораторные исследования");
            Console.WriteLine("3. Разработать план лечения");
            Console.WriteLine("4. Контролировать прием лекарственных препаратов");
            Console.WriteLine("5. Провести разъяснительную беседу с пациентом");
        }

        public void PrescribeMedication(Patient patient, string medication)
        {
            Console.WriteLine($"Пациенту {patient.LastName} {patient.FirstName} назначен препарат: {medication}");
            NotifyDoctors($"Назначен препарат {medication} пациенту {patient.LastName} {patient.FirstName}");
        }
    }
}