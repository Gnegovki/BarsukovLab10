
using System.Text;


namespace BarsukovLab10
{
    public class Surgery : Department
    {
        private int operatingRooms;
        private int sterilizationUnits;

        public Surgery() : base()
        {
            this.operatingRooms = 3;
            this.sterilizationUnits = 2;
        }

        public Surgery(int departmentId) : base(departmentId)
        {
            this.operatingRooms = 3;
            this.sterilizationUnits = 2;
        }

        public Surgery(int departmentId, string name) : base(departmentId, name)
        {
            this.operatingRooms = 3;
            this.sterilizationUnits = 2;
        }

        public Surgery(int departmentId, string name, Doctor headOfDepartment)
            : base(departmentId, name, headOfDepartment)
        {
            this.operatingRooms = 3;
            this.sterilizationUnits = 2;
        }

        public int OperatingRooms
        {
            get { return operatingRooms; }
            set { operatingRooms = value; }
        }

        public int SterilizationUnits
        {
            get { return sterilizationUnits; }
            set { sterilizationUnits = value; }
        }

        public int GetAvailableOperatingRooms()
        {
            return operatingRooms;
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
            report.AppendLine($"Количество операционных: {operatingRooms}");
            report.AppendLine($"Количество стерилизационных установок: {sterilizationUnits}");
            return report.ToString();
        }

        public override void SpecializedFunctionality()
        {
            Console.WriteLine("\nХирургическое отделение: Подготовка к операции");
            Console.WriteLine("1. Провести предоперационное обследование пациента");
            Console.WriteLine("2. Обеспечить стерильность операционной");
            Console.WriteLine("3. Проверить готовность оборудования");
            Console.WriteLine("4. Заполнить операционный журнал");
            Console.WriteLine("5. Подготовить послеоперационную палату");
        }

        public void ScheduleSurgery(Patient patient, DateTime date)
        {
            Console.WriteLine($"Операция пациенту {patient.LastName} {patient.FirstName} запланирована на {date:ДД.MM.ГГГГ ЧЧ:ММ}");
            NotifyDoctors($"Запланирована операция пациенту {patient.LastName} {patient.FirstName}");
        }
    }
}