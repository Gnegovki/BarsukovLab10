
namespace BarsukovLab10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Hospital hospital = new Hospital(1, "Городская больница 1", "ул. Свердлова, 24");
            Console.WriteLine($"Создана больница: {hospital.Name}");
            Console.WriteLine($"Всего создано больниц: {Hospital.GetTotalHospitals()}");
            Console.WriteLine($"Максимальное количество отделений: {Hospital.MAX_DEPARTMENTS}");

            Console.WriteLine("\n Создание врачей ");
            Cardiologist doctor1 = new Cardiologist(101, "Иван", "Абвгдев");
            Surgeon doctor2 = new Surgeon(102, "Марас", "Шакур");
            Therapist doctor3 = new Therapist(103, "Вова", "Адидас");

            Console.WriteLine($"Врач: {doctor1.LastName} {doctor1.FirstName}, Специализация: {doctor1.Specialization}");
            Console.WriteLine($"Врач: {doctor2.LastName} {doctor2.FirstName}, Специализация: {doctor2.Specialization}");
            Console.WriteLine($"Врач: {doctor3.LastName} {doctor3.FirstName}, Специализация: {doctor3.Specialization}");

            Console.WriteLine("\nСоздание пациентов");
            Patient patient1 = new Patient(1001, "Генерал", "Генералович", new DateTime(1980, 5, 15), "Отказ почек");
            Patient patient2 = new Patient(1002, "Олег", "Такойто", new DateTime(1995, 8, 22), "Гастрит");
            Patient patient3 = new Patient(1003, "Анна", "Петрова", new DateTime(2000, 3, 10), "Гипертония");

            Console.WriteLine(patient1);
            Console.WriteLine(patient2);
            Console.WriteLine(patient3);

            Console.WriteLine("\n Добавление пациентов к врачам (первая версия AddPatient)");
            doctor1.AddPatient(patient1);
            doctor2.AddPatient(patient2);
            doctor3.AddPatient(patient3);

            Console.WriteLine("\nДемонстрация перегрузки AddPatient");
            doctor1.AddPatient(1004, "Елена", "Сидорова", new DateTime(1992, 7, 18), "Тахикардия");

            Console.WriteLine("\nОсмотр пациентов врачами");
            doctor1.ExaminePatient(patient1);
            doctor2.ExaminePatient(patient2);
            doctor3.ExaminePatient(patient3);

            Console.WriteLine("\nСоздание отделений");
            Cardiology cardiology = new Cardiology(201, "Кардиологическое отделение", doctor1);
            cardiology.Beds = new bool[] { true, true, false, true, false };
            cardiology.EchocardiographCount = 3;

            Surgery surgery = new Surgery(202, "Хирургическое отделение", doctor2);
            surgery.Beds = new bool[] { true, true, true, false };
            surgery.OperatingRooms = 3;

            Therapeutic therapeutic = new Therapeutic(203, "Терапевтическое отделение", doctor3);
            therapeutic.Beds = new bool[] { true, false, true, true, true, false };
            therapeutic.TherapyRooms = 5;

            cardiology.AddDoctor(doctor1);
            surgery.AddDoctor(doctor2);
            therapeutic.AddDoctor(doctor3);

            Console.WriteLine("\n Добавление отделений в больницу ");
            hospital.AddDepartment(cardiology);
            hospital.AddDepartment(surgery);
            hospital.AddDepartment(therapeutic);

            hospital.DisplayAllDepartments();

            Console.WriteLine("\nПоиск отделения по ID ");
            Department foundDept = hospital.FindDepartmentById(202);
            if (foundDept != null)
            {
                Console.WriteLine($"Найдено отделение: {foundDept.Name}");
            }

            Console.WriteLine("\nУдаление отделения");
            hospital.RemoveDepartment(202);
            hospital.DisplayAllDepartments();

            Console.WriteLine("\nСпециализированная функциональность");
            cardiology.SpecializedFunctionality();
            surgery.SpecializedFunctionality();
            therapeutic.SpecializedFunctionality();

            Console.WriteLine("\nСистема уведомлений ");
            cardiology.NotifyNewPatient(patient3);
            surgery.NotifyProtocolUpdate("Лапароскопическая хирургия");
            therapeutic.NotifyEquipmentCheck();

            Console.WriteLine("\n Специфические методы отделений");
            cardiology.PerformEchocardiogram(patient3);
            surgery.ScheduleSurgery(patient2, DateTime.Now.AddDays(3));
            therapeutic.PrescribeMedication(patient1, "Амоксициллин");

            Console.WriteLine("\nОтчеты по отделениям");
            Console.WriteLine(cardiology.GetDepartmentReport());
            Console.WriteLine(surgery.GetDepartmentReport());
            Console.WriteLine(therapeutic.GetDepartmentReport());

            Console.WriteLine("\n Статистика по больнице ");
            Console.WriteLine($"Всего коек: {hospital.GetTotalBeds()}");
            Console.WriteLine($"Свободных коек: {hospital.GetTotalAvailableBeds()}");
            Console.WriteLine($"Всего врачей: {hospital.GetTotalDoctors()}");

            Console.WriteLine("\nНажмите любую клавишу для завершения...");
            Console.ReadKey();
        }
    }
}