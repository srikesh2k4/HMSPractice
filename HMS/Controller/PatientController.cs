using HMS.Controller.Interfaces;
using HMS.Data.Dto;
using HMS.Data.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HMS.Controller;

[ApiController]
[Route("/api/[controller]")]
public class PatientController(IPatientRepository patientRepository) : ControllerBase, IPatientController
{
    [HttpPost]
    public async Task<IActionResult> Insert_Patient(InsertPatientDto insertPatientDto)
    {
        try
        {
            var patientId = await patientRepository.Insert_Patient(insertPatientDto);
            return StatusCode(201, new
            {
                Message="Successfully inserted",
                PatientId=patientId
            });
        }
        catch (Exception e)
        {
            Console.WriteLine("Insert_Patient error",e);
           return StatusCode(500, new
            {
                Message = "Insert unsuccessful"
            });
        }
    }
    [HttpGet]
    public async Task<IActionResult> Show_All_Patient()
    {
        var result = await patientRepository.Display_All_Patients();
        return StatusCode(200, result);
    }
    
    [HttpGet]
    [Route("{id:int}")]
    public async Task<IActionResult> Show_All_Patient_By_Id(int id)
    {
        var result = await patientRepository.Display_Patient_By_Id(id);
        return StatusCode(200, result);
    }

    [HttpPut]
    [Route("{id:int}")]
    public async Task<IActionResult> Update_Patient(InsertPatientDto insertPatientDto, int id)
    {
        var updated = await patientRepository.Update_Patient(insertPatientDto, id);
        if (!updated)
        {
            return NotFound();
        }
        return StatusCode(200, new
        {
            Message = $"Updated Patient {id}"
        });
    }

    [HttpDelete]
    [Route("{patientId:int}")]
    public async Task<IActionResult> Delete_Patient(int patientId)
    {
        try
        {
           var deleted =  await patientRepository.Delete_Patient(patientId);
           if (!deleted)
           {
               return NotFound();
           }
           return StatusCode(200, new
           {
               Message = "Deleted Successfully"
           });
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
}