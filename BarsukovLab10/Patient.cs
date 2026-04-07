

namespace BarsukovLab10
{
    public class Patient
    {
        private int patientId;
        private string firstName;
        private string lastName;
        private DateTime dateOfBirth;
        private string diagnosis;

        public Patient(int patientId)
        {
            this.patientId = patientId;
        }

        public Patient(int patientId, string firstName) : this(patientId)
        {
            this.firstName = firstName;
        }

        public Patient(int patientId, string firstName, string lastName) : this(patientId, firstName)
        {
            this.lastName = lastName;
        }

        public Patient(int patientId, string firstName, string lastName, DateTime dateOfBirth) : this(patientId, firstName, lastName)
        {
            this.dateOfBirth = dateOfBirth;
        }

        public Patient(int patientId, string firstName, string lastName, DateTime dateOfBirth, string diagnosis) : this(patientId, firstName, lastName, dateOfBirth)
        {
            this.diagnosis = diagnosis;
        }

        public int PatientId
        {
            get { return patientId; }
        }

        public string FirstName
        {
            get { return firstName; }
            set { firstName = value; }
        }

        public string LastName
        {
            get { return lastName; }
            set { lastName = value; }
        }

        public DateTime DateOfBirth
        {
            get { return dateOfBirth; }
            set { dateOfBirth = value; }
        }

        public string Diagnosis
        {
            get { return diagnosis; }
            set { diagnosis = value; }
        }

        public void UpdateDiagnosis(string newDiagnosis)
        {
            this.diagnosis = newDiagnosis;
        }

        public int GetAge()
        {
            DateTime today = DateTime.Now;
            int age = today.Year - dateOfBirth.Year;
            if (dateOfBirth.Date > today.AddYears(-age))
            {
                age--;
            }
            return age;
        }

        public override string ToString()
        {
            return "Patient ID: " + patientId + ", Имя: " + firstName + " " + lastName + ", Возраст: " + GetAge() + ", Диагноз: " + diagnosis;
        }
    }
}