using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPF.Hospital.DTO;
using WPF.Hospital.Repository;
using WPF.Hospital.Service.Interface;

namespace WPF.Hospital.Service
{
    public class PatientService : IPatientService
    {
        public readonly IPatientRepository _patientRepository;
        public readonly IHistoryRepository _historyRepository;

        public PatientService(IPatientRepository patrientRepository, IHistoryRepository historyRepository)
        {
            _historyRepository = historyRepository;
            _patientRepository = patrientRepository;
        }
        public (bool Ok, string Message) Create(Patient patient)
        {
            if (patient == null)
                return (false, "Patient cannot be empty");

            if (string.IsNullOrWhiteSpace(patient.FirstName))
                return (false, "First Name must not be empty");

            if (string.IsNullOrEmpty(patient.LastName))
                return (false, "Last Name must not be empty");

            if (patient.Age <= 0)
                return (false, "Age must be greater than 0");

            if (patient.BirthDate <= DateTime.Today)
                return (false, "Birthdate must be earlier than today");

            var calculatedAge = DateTime.Today.Year - patient.BirthDate.Year;
            if (patient.BirthDate.Date > DateTime.Today.AddYears(-calculatedAge))
                calculatedAge--;

            if (calculatedAge != patient.Age)
                return (false, "Age must be consistent with Birthdate");

            var calculatedAge = DateTime.Today.Year - patient.BirthDate.Year;
            var cutoffDate = DateTime.Today.AddYears(-calculatedAge);
            Console.WriteLine($"BirthDate: {patient.BirthDate.Date}, CutoffDate: {cutoffDate}, CalculatedAge(before adjust): {calculatedAge}");

            if (patient.BirthDate.Date > cutoffDate)
            {
                calculatedAge--;
                Console.WriteLine($"Adjusted CalculatedAge: {calculatedAge}");
            }

            Console.WriteLine($"Input Age: {patient.Age}, Calculated Age: {calculatedAge}");

            try
            {
                
                var newPatient = new Model.Patient
                {
                    FirstName = patient.FirstName,
                    LastName = patient.LastName,
                    Age = patient.Age,
                    Birthdate = patient.BirthDate
                };
                _patientRepository.Add(newPatient);
                _patientRepository.Save();

                return (true, "Patient created Successfully");
            }
            catch (Exception ex)
            {
                return(false,$"Error creating patient: {ex.Message}");
            }
        }

        public (bool Ok, string Message) Delete(int id)
        {
            throw new NotImplementedException();
        }

        public Patient? Get(int id)
        {
            throw new NotImplementedException();
        }

        public List<Patient> GetAll()
        {
            throw new NotImplementedException();
        }

        public (bool Ok, string Message) Update(Patient patient)
        {
            throw new NotImplementedException();
        }
    }
}
