using HMS.Data.Dto;
using Microsoft.AspNetCore.Mvc;

namespace HMS.Controller.Interfaces;

public interface IPatientController
{
    public Task<IActionResult> Insert_Patient(InsertPatientDto insertPatientDto);
    public Task<IActionResult> Show_All_Patient();
    public Task<IActionResult> Show_All_Patient_By_Id(int patientId);
    public Task<IActionResult> Update_Patient(InsertPatientDto insertPatientDto, int patientId);
    public Task<IActionResult> Delete_Patient(int patientId);
}