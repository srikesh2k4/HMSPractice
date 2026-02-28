using HMS.Data.Dto;
using HMS.Model;

namespace HMS.Data.Interfaces;

public interface IPatientRepository
{
    public Task<int> Insert_Patient(InsertPatientDto patientDto);
    public Task<List<Patient>> Display_All_Patients();
    public Task<List<Patient>> Display_Patient_By_Id(int patientId);
    public Task<bool> Update_Patient(InsertPatientDto patientDto,int id);
    public Task<bool> Delete_Patient(int id);
}