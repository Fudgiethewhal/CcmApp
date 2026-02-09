using Dapper;
using System.Data;
using CcmApp.Models;

namespace CcmApp.Data;
public class PatientRepo
{
  private readonly IDbConnection _db;
  public PatientRepo(IDbConnection db) => _db = db;

  public Task<IEnumerable<Patient>> Search(string? q)
  {
    q ??= "";
    return _db.QueryAsync<Patient>(@"
      SELECT PatientId, FirstName, LastName, Dob, MedicareId, Phone, Address1, City, State, Zip, Status
      FROM Patients
      WHERE (FirstName + ' ' + LastName LIKE @q OR MedicareId LIKE @q OR Phone LIKE @q)
      ORDER BY LastName, FirstName",
      new { q = "%" + q + "%" });
  }

  public Task<Patient?> Get(int id) =>
    _db.QuerySingleOrDefaultAsync<Patient>(@"
      SELECT PatientId, FirstName, LastName, Dob, MedicareId, Phone, Address1, City, State, Zip, Status
      FROM Patients WHERE PatientId=@id", new { id });

  public async Task<int> Create(Patient p)
  {
    var id = await _db.ExecuteScalarAsync<int>(@"
      INSERT INTO Patients (FirstName, LastName, Dob, MedicareId, Phone, Address1, City, State, Zip, Status)
      VALUES (@FirstName, @LastName, @Dob, @MedicareId, @Phone, @Address1, @City, @State, @Zip, @Status);
      SELECT CAST(SCOPE_IDENTITY() as int);", p);
    return id;
  }

  public Task Update(Patient p) =>
    _db.ExecuteAsync(@"
      UPDATE Patients SET FirstName=@FirstName, LastName=@LastName, Dob=@Dob, MedicareId=@MedicareId,
        Phone=@Phone, Address1=@Address1, City=@City, State=@State, Zip=@Zip, Status=@Status
      WHERE PatientId=@PatientId", p);
      public Task Deactivate(int patientId) =>
    _db.ExecuteAsync(
      "UPDATE Patients SET Status='Inactive' WHERE PatientId=@patientId",
      new { patientId }
    );
}
