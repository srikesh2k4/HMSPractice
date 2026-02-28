using System.Data;
using HMS.Data.Dto;
using HMS.Data.Interfaces;
using HMS.Model;
using Microsoft.Data.SqlClient;

namespace HMS.Data.Respository;

public class PatientRepository:IPatientRepository
{
    private readonly string? _sqlconnection;


    public PatientRepository(IConfiguration configuration)
    {
        _sqlconnection = configuration.GetConnectionString("DefaultConnection");
    }


    public async Task<int> Insert_Patient(InsertPatientDto patientDto)
    {
        await using var connection = new SqlConnection(_sqlconnection);
        await using var command = new SqlCommand("Insert_Patient", connection);
        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.Add("@PatientName", SqlDbType.NVarChar, 100)
            .Value = patientDto.PatientName;

        command.Parameters.Add("@Age", SqlDbType.Int)
            .Value = patientDto.Age;

        command.Parameters.Add("@Gender", SqlDbType.NVarChar, 10)
            .Value = patientDto.Gender;

        command.Parameters.Add("@Email", SqlDbType.NVarChar, 150)
            .Value = patientDto.Email;

        command.Parameters.Add("@Address", SqlDbType.NVarChar, 250)
            .Value = patientDto.Address;
        command.Parameters.Add("@Phone", SqlDbType.NVarChar, 15)
            .Value = patientDto.Phone;

        try
        {
            await connection.OpenAsync();
            var newPatientId = await command.ExecuteScalarAsync();
            return Convert.ToInt32(newPatientId);
        }
        catch(SqlException sqlException)
        {
            throw new Exception("inserting into database error", sqlException);
        }
    }

    public async Task<List<Patient>> Display_All_Patients()
    {
        var result = new List<Patient>();
        await using var connection = new SqlConnection(_sqlconnection);
        await using var command = new SqlCommand("Display_All_Patient", connection);
        command.CommandType = CommandType.StoredProcedure;
        try
        {
            await connection.OpenAsync();
            var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                result.Add(new Patient
                {
                    PatientID = reader.GetInt32(reader.GetOrdinal("PatientID")),
                    PatientName = reader.GetString(reader.GetOrdinal("PatientName")),
                    Age = reader.GetInt32(reader.GetOrdinal("Age")),
                    Gender = reader.GetString(reader.GetOrdinal("Gender")),
                    Phone = reader.GetString(reader.GetOrdinal("Phone")),
                    Email = reader.GetString(reader.GetOrdinal("Email")),
                    Address = reader.GetString(reader.GetOrdinal("Address")),
                    RegistrationDate = reader.GetDateTime(reader.GetOrdinal("RegistrationDate"))
                });
            }

            return result;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<List<Patient>> Display_Patient_By_Id(int patientId)
    {
        var patient = new List<Patient>();
       await using  var connection = new SqlConnection(_sqlconnection);
       await using var command = new SqlCommand("Display_Patient_By_Id", connection);
       command.CommandType = CommandType.StoredProcedure;
       command.Parameters.Add("@PatientId", SqlDbType.Int).Value = patientId;
       try
       {
           await connection.OpenAsync();
           var reader = await command.ExecuteReaderAsync();
           while (await reader.ReadAsync())
           {
               patient.Add(new Patient
               {
                   PatientID = reader.GetInt32(reader.GetOrdinal("PatientID")),
                   PatientName = reader.GetString(reader.GetOrdinal("PatientName")),
                   Age = reader.GetInt32(reader.GetOrdinal("Age")),
                   Gender = reader.GetString(reader.GetOrdinal("Gender")),
                   Phone = reader.GetString(reader.GetOrdinal("Phone")),
                   Email = reader.GetString(reader.GetOrdinal("Email")),
                   Address = reader.GetString(reader.GetOrdinal("Address")),
                   RegistrationDate = reader.GetDateTime(reader.GetOrdinal("RegistrationDate"))
               });
           }

           return patient;

       }
       catch (Exception e)
       {
           Console.WriteLine(e);
           throw;
       }


    }

    public async Task<bool> Update_Patient(InsertPatientDto patientDto,int id)
    {
       await using var connection = new SqlConnection(_sqlconnection);
       await using var command = new SqlCommand("Update_Patient", connection);
       command.CommandType = CommandType.StoredProcedure;
       command.Parameters.Add("@PatientId",SqlDbType.Int).Value =  id;
       command.Parameters.Add("@PatientName", SqlDbType.Char,100).Value = patientDto.PatientName;
        command.Parameters.Add("@Age", SqlDbType.Int).Value = patientDto.Age;
        command.Parameters.Add("@Gender", SqlDbType.VarChar, 10).Value = patientDto.Gender;
        command.Parameters.Add("@Phone", SqlDbType.VarChar, 15).Value = patientDto.Phone;
        command.Parameters.Add("@Email", SqlDbType.VarChar, 100).Value = patientDto.Email;
        command.Parameters.Add("@Address", SqlDbType.VarChar, 255).Value = patientDto.Address;
        try
        {
            await connection.OpenAsync();
            var rowAffected = await command.ExecuteNonQueryAsync();
            return rowAffected > 0;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<bool> Delete_Patient(int id)
    {
       await using var connection = new SqlConnection(_sqlconnection);
       await using var command = new SqlCommand("Delete_Patient",connection);
       command.CommandType = CommandType.StoredProcedure;
       command.Parameters.Add("@PatientId", SqlDbType.Int).Value = id;
       try
       {
          await connection.OpenAsync();
          var affectedRow = await command.ExecuteNonQueryAsync();
          return affectedRow > 0;
       }
       catch (Exception e)
       {
           Console.WriteLine(e);
           throw;
       }
    }
}