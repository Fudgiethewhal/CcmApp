using Dapper;
using System.Data;
using CcmApp.Models;

namespace CcmApp.Data;

public class ConsentRepo
{
    private readonly IDbConnection _db;
    public ConsentRepo(IDbConnection db) => _db = db;

    public Task<IEnumerable<Consent>> ForPatient(int patientId) =>
        _db.QueryAsync<Consent>(@"
            SELECT ConsentId, PatientId, ConsentType, ConsentedAt, Notes, CreatedByUserId
            FROM Consents
            WHERE PatientId = @patientId
            ORDER BY ConsentedAt DESC, ConsentId DESC;",
            new { patientId });

    public Task<Consent?> GetLatest(int patientId) =>
        _db.QuerySingleOrDefaultAsync<Consent>(@"
            SELECT TOP 1 ConsentId, PatientId, ConsentType, ConsentedAt, Notes, CreatedByUserId
            FROM Consents
            WHERE PatientId = @patientId
            ORDER BY ConsentedAt DESC, ConsentId DESC;",
            new { patientId });

    public Task Add(Consent c) =>
        _db.ExecuteAsync(@"
            INSERT INTO Consents (PatientId, ConsentType, ConsentedAt, Notes, CreatedByUserId)
            VALUES (@PatientId, @ConsentType, @ConsentedAt, @Notes, @CreatedByUserId);", c);
}
