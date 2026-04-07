namespace BarsukovLab10
{
    public abstract class Department
    {
        protected int departmentId;
        protected string name;
        protected Doctor headOfDepartment;
        protected List<Doctor> doctors;
        protected bool[] beds;

        public Department()
        {
            this.doctors = new List<Doctor>();
            this.beds = new bool[0];
        }

        public Department(int departmentId) : this()
        {
            this.departmentId = departmentId;
        }

        public Department(int departmentId, string name) : this(departmentId)
        {
            this.name = name;
        }

        public Department(int departmentId, string name, Doctor headOfDepartment) : this(departmentId, name)
        {
            this.headOfDepartment = headOfDepartment;
        }

        public int DepartmentId
        {
            get { return departmentId; }
        }

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public Doctor HeadOfDepartment
        {
            get { return headOfDepartment; }
            set { headOfDepartment = value; }
        }

        public List<Doctor> Doctors
        {
            get { return doctors; }
            set { doctors = value; }
        }

        public bool[] Beds
        {
            get { return beds; }
            set { beds = value; }
        }

        public void AddDoctor(Doctor doctor)
        {
            doctors.Add(doctor);
            NotifyDoctors($"Новый врач добавлен в отделение: {doctor.FirstName} {doctor.LastName}");
        }

        public bool RemoveDoctor(int doctorId)
        {
            for (int i = 0; i < doctors.Count; i++)
            {
                if (doctors[i].DoctorId == doctorId)
                {
                    doctors.RemoveAt(i);
                    NotifyDoctors($"Врач с ID {doctorId} удален из отделения");
                    return true;
                }
            }
            return false;
        }

        public Doctor FindDoctor(int doctorId)
        {
            for (int i = 0; i < doctors.Count; i++)
            {
                if (doctors[i].DoctorId == doctorId)
                {
                    return doctors[i];
                }
            }
            return null;
        }

        public int GetAvailableBeds()
        {
            int available = 0;
            if (beds != null)
            {
                for (int i = 0; i < beds.Length; i++)
                {
                    if (beds[i] == true)
                    {
                        available++;
                    }
                }
            }
            return available;
        }

        protected void NotifyDoctors(string message)
        {
            foreach (Doctor doctor in doctors)
            {
                Console.WriteLine($"Уведомление для доктора {doctor.FirstName} {doctor.LastName} из отделения {name}: {message}");
            }
        }

        public void NotifyNewPatient(Patient patient)
        {
            NotifyDoctors($"Поступил новый пациент: {patient.LastName} {patient.FirstName}");
        }

        public void NotifyProtocolUpdate(string protocolName)
        {
            NotifyDoctors($"Обновлен протокол лечения {protocolName}");
        }

        public void NotifyEquipmentCheck()
        {
            NotifyDoctors("Плановая проверка медицинского оборудования");
        }

        public void NotifySeminar(string seminarTopic)
        {
            NotifyDoctors($"Приглашение на семинар: {seminarTopic}");
        }

        public void NotifyScheduleChange()
        {
            NotifyDoctors("Изменение рабочего расписания");
        }

        public abstract string GetDepartmentReport();
        public abstract void SpecializedFunctionality();
    }
}