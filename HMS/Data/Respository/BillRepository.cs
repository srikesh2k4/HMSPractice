using System.Data;
using HMS.Data.Dto;
using HMS.Data.Interfaces;
using HMS.Model;
using Microsoft.Data.SqlClient;

namespace HMS.Data.Respository;

public class BillRepository(IConfiguration configuration) : IBillRepository
{
    private readonly string? _sqlConnection = configuration.GetConnectionString("DefaultConnection");

    public async Task<int> Insert_Bill(InsertBillDto insertBillDto)
    {
        await using var connection = new SqlConnection(_sqlConnection);
        await using var command = new SqlCommand("Insert_Bill", connection);
        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.Add("@PatientId", SqlDbType.Int).Value = insertBillDto.PatientId;
        command.Parameters.Add("@BillDate", SqlDbType.DateTime).Value = insertBillDto.BillDate;
        var amount = command.Parameters.Add("@Amount",SqlDbType.Decimal);
        amount.Precision = 10;
        amount.Scale = 2;
        amount.Value = insertBillDto.Amount;
        command.Parameters.Add("@Status", SqlDbType.VarChar, 20).Value = insertBillDto.Status;
        try
        {
            await connection.OpenAsync();
           var newBillId =  await command.ExecuteScalarAsync();
           return Convert.ToInt32(newBillId);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<List<BillDisplayDto>> Display_All_Bills(int patientId)
    {
        var bills = new List<BillDisplayDto>();
        await using var connection = new SqlConnection(_sqlConnection);
        await using var command = new SqlCommand("Display_All_Bills", connection);
        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.Add("@PatientId", SqlDbType.Int).Value = patientId;
        try
        {
            await connection.OpenAsync();
            var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                bills.Add(new
                BillDisplayDto{
                    PatientID = reader.GetInt32(reader.GetOrdinal("PatientID")),
                    PatientName = reader.GetString(reader.GetOrdinal("PatientName")),
                    Age = reader.GetInt32(reader.GetOrdinal("Age")),
                    Email = reader.GetString(reader.GetOrdinal("Email")),
                    BillID = reader.GetInt32(reader.GetOrdinal("BillID")),
                    BillDate = reader.GetDateTime(reader.GetOrdinal("BillDate")),
                    Amount = reader.GetDecimal(reader.GetOrdinal("Amount")),
                    Status = reader.GetString(reader.GetOrdinal("Status"))
                });
            }

            return bills;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<List<BillDisplayDto>> Display_Bill_By_BillId(int patientId,int BillId)
    {
        List<BillDisplayDto> bill = new List<BillDisplayDto>();
        await using var connection = new SqlConnection(_sqlConnection);
        await using var command = new SqlCommand("Display_Bill_BillId", connection);
        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.Add("@PatientId", SqlDbType.Int).Value = patientId;
        command.Parameters.Add("@BillId", SqlDbType.Int).Value = BillId;
        try
        {
            await connection.OpenAsync();
            var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                bill.Add(new BillDisplayDto
                {
                    PatientID = reader.GetInt32(reader.GetOrdinal("PatientID")),
                    PatientName = reader.GetString(reader.GetOrdinal("PatientName")),
                    Age = reader.GetInt32(reader.GetOrdinal("Age")),
                    Email = reader.GetString(reader.GetOrdinal("Email")),
                    BillID = reader.GetInt32(reader.GetOrdinal("BillID")),
                    BillDate = reader.GetDateTime(reader.GetOrdinal("BillDate")),
                    Amount = reader.GetDecimal(reader.GetOrdinal("Amount")),
                    Status = reader.GetString(reader.GetOrdinal("Status"))
                });
            }

            return bill;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<bool> Update_Bill(int patientId,int billId,UpdateBillDto updateBillDto)
    {
        await using var connection = new SqlConnection(_sqlConnection);
        await using var command = new SqlCommand("Update_Bill", connection);
        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.Add("@PatientId", SqlDbType.Int).Value = patientId;
        command.Parameters.Add("@BillId", SqlDbType.Int).Value = billId;
        command.Parameters.Add("@BillDate", SqlDbType.DateTime).Value = updateBillDto.BillDate;
        command.Parameters.Add("@Status", SqlDbType.VarChar, 20).Value = updateBillDto.Status;
        var update = command.Parameters.Add("@Amount", SqlDbType.Decimal);
        update.Precision = 10;
        update.Scale = 2;
        update.Value = updateBillDto.Amount;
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

    public async Task<bool> Delete_Bill(int patientId,int billId)
    {
        await using var connection = new SqlConnection(_sqlConnection);
        await using var command = new SqlCommand("Delete_Bill", connection);
        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.Add("@PatientId", SqlDbType.Int).Value = patientId;
        command.Parameters.Add("@BillId", SqlDbType.Int).Value = billId;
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
}