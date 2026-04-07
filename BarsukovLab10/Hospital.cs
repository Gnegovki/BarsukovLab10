

namespace BarsukovLab10
{
    public class Hospital
    {
        private int hospitalId;
        private string name;
        private string address;
        private List<Department> departments;

        private static int hospitalCount = 0;
        public const int MAX_DEPARTMENTS = 10;

        public Hospital(int hospitalId)
        {
            this.hospitalId = hospitalId;
            this.departments = new List<Department>();
            hospitalCount++;
        }

        public Hospital(int hospitalId, string name) : this(hospitalId)
        {
            this.name = name;
        }

        public Hospital(int hospitalId, string name, string address) : this(hospitalId, name)
        {
            this.address = address;
        }

        public int HospitalId
        {
            get { return hospitalId; }
        }

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public string Address
        {
            get { return address; }
            set { address = value; }
        }

        public List<Department> Departments
        {
            get { return departments; }
            set { departments = value; }
        }

        public static int GetTotalHospitals()
        {
            return hospitalCount;
        }

        public void AddDepartment(Department department)
        {
            if (departments.Count >= MAX_DEPARTMENTS)
            {
                Console.WriteLine($"Невозможно добавить отделение. Максимальное количество отделений: {MAX_DEPARTMENTS}");
                return;
            }

            if (!departments.Contains(department))
            {
                departments.Add(department);
                Console.WriteLine($"Отделение {department.Name} добавлено в больницу {name}");
            }
            else
            {
                Console.WriteLine($"Отделение {department.Name} уже существует в больнице {name}");
            }
        }

        public bool RemoveDepartment(int departmentId)
        {
            for (int i = 0; i < departments.Count; i++)
            {
                if (departments[i].DepartmentId == departmentId)
                {
                    string departmentName = departments[i].Name;
                    departments.RemoveAt(i);
                    Console.WriteLine($"Отделение {departmentName} (ID: {departmentId}) удалено из больницы {name}");
                    return true;
                }
            }
            Console.WriteLine($"Отделение с ID {departmentId} не найдено в больнице {name}");
            return false;
        }

        public bool RemoveDepartment(Department department)
        {
            if (departments.Contains(department))
            {
                departments.Remove(department);
                Console.WriteLine($"Отделение {department.Name} удалено из больницы {name}");
                return true;
            }
            Console.WriteLine($"Отделение {department.Name} не найдено в больнице {name}");
            return false;
        }

        public Department FindDepartmentById(int departmentId)
        {
            foreach (Department department in departments)
            {
                if (department.DepartmentId == departmentId)
                {
                    return department;
                }
            }
            return null;
        }

        public Department FindDepartmentByName(string name)
        {
            foreach (Department department in departments)
            {
                if (department.Name == name)
                {
                    return department;
                }
            }
            return null;
        }

        public void DisplayAllDepartments()
        {
            Console.WriteLine($"\nОтделения больницы {name}");
            if (departments.Count == 0)
            {
                Console.WriteLine("Нет отделений");
            }
            else
            {
                for (int i = 0; i < departments.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {departments[i].Name} (ID: {departments[i].DepartmentId})");
                }
            }
        }

        public int GetTotalBeds()
        {
            int total = 0;
            foreach (Department department in departments)
            {
                if (department.Beds != null)
                {
                    total += department.Beds.Length;
                }
            }
            return total;
        }

        public int GetTotalAvailableBeds()
        {
            int total = 0;
            foreach (Department department in departments)
            {
                total += department.GetAvailableBeds();
            }
            return total;
        }

        public int GetTotalDoctors()
        {
            int total = 0;
            foreach (Department department in departments)
            {
                total += department.Doctors.Count;
            }
            return total;
        }
    }
}