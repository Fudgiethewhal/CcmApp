using Dapper;
using System.Data;
using CcmApp.Models;


namespace CcmApp.Data;

public class CarePlanRepo
{
    private readonly IDbConnection _db;
    public CarePlanRepo(IDbConnection db) => _db = db;

    public Task<CarePlan?> GetByPatient(int patientId) =>
        _db.QuerySingleOrDefaultAsync<CarePlan>(@"
            SELECT CarePlanId, PatientId, Goals, Barriers, Interventions, Medications, LastUpdatedAt, UpdatedByUserId
            FROM CarePlans
            WHERE PatientId = @patientId;",
            new { patientId });

    public Task<int> Create(int patientId, string? goals, string? barriers, string? interventions, string? medications, int updatedByUserId)
        => _db.ExecuteScalarAsync<int>(@"
            INSERT INTO CarePlans (PatientId, Goals, Barriers, Interventions, Medications, LastUpdatedAt, UpdatedByUserId)
            VALUES (@patientId, @goals, @barriers, @interventions, @medications, SYSUTCDATETIME(), @updatedByUserId);
            SELECT CAST(SCOPE_IDENTITY() as int);",
            new { patientId, goals, barriers, interventions, medications, updatedByUserId });

    public Task Update(int carePlanId, int patientId, string? goals, string? barriers, string? interventions, string? medications, int updatedByUserId)
        => _db.ExecuteAsync(@"
            UPDATE CarePlans
            SET Goals = @goals,
                Barriers = @barriers,
                Interventions = @interventions,
                Medications = @medications,
                LastUpdatedAt = SYSUTCDATETIME(),
                UpdatedByUserId = @updatedByUserId
            WHERE CarePlanId = @carePlanId AND PatientId = @patientId;",
            new { carePlanId, patientId, goals, barriers, interventions, medications, updatedByUserId });
}
