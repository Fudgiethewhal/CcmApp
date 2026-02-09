using Dapper;
using System.Data;


public record BillingRow(int PatientId, string FirstName, string LastName, int TotalMinutes, string Status, string CptCode);

public class BillingRepo
{
  private readonly IDbConnection _db;
  public BillingRepo(IDbConnection db) => _db = db;

  public Task<IEnumerable<BillingRow>> GetMonthReport(DateTime monthStart)
  {
    var next = monthStart.AddMonths(1);

    return _db.QueryAsync<BillingRow>(@"
      WITH mins AS (
        SELECT p.PatientId, p.FirstName, p.LastName,
               COALESCE(SUM(a.MinutesSpent), 0) AS TotalMinutes
        FROM Patients p
        LEFT JOIN CcmActivities a
          ON a.PatientId = p.PatientId
         AND a.ActivityAt >= @monthStart AND a.ActivityAt < @next
        WHERE p.Status='Active'
        GROUP BY p.PatientId, p.FirstName, p.LastName
      )
      SELECT m.PatientId, m.FirstName, m.LastName, m.TotalMinutes,
             COALESCE(b.Status, CASE WHEN m.TotalMinutes >= 20 THEN 'Ready' ELSE 'NotMet' END) AS Status,
             COALESCE(b.CptCode, '99490') AS CptCode
      FROM mins m
      LEFT JOIN BillingMonths b
        ON b.PatientId=m.PatientId AND b.MonthStart=@monthStart
      ORDER BY m.LastName, m.FirstName;",
      new { monthStart, next });
  }

  public Task UpsertMonth(int patientId, DateTime monthStart, string status, string cptCode) =>
    _db.ExecuteAsync(@"
      MERGE BillingMonths AS target
      USING (SELECT @patientId AS PatientId, @monthStart AS MonthStart) AS src
      ON target.PatientId=src.PatientId AND target.MonthStart=src.MonthStart
      WHEN MATCHED THEN UPDATE SET Status=@status, CptCode=@cptCode
      WHEN NOT MATCHED THEN INSERT (PatientId, MonthStart, Status, CptCode) VALUES (@patientId, @monthStart, @status, @cptCode);",
      new { patientId, monthStart, status, cptCode });
}
