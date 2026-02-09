using Dapper;
using System.Data;
using CcmApp.Models;

public class ActivityRepo
{
  private readonly IDbConnection _db;
  public ActivityRepo(IDbConnection db) => _db = db;

  public Task<IEnumerable<CcmActivity>> ForPatient(int patientId, DateTime? from = null, DateTime? to = null)
  {
    from ??= DateTime.UtcNow.AddMonths(-3);
    to ??= DateTime.UtcNow.AddDays(1);

    return _db.QueryAsync<CcmActivity>(@"
      SELECT ActivityId, PatientId, PerformedByUserId, ActivityType, ActivityAt, MinutesSpent, Notes
      FROM CcmActivities
      WHERE PatientId=@patientId AND ActivityAt >= @from AND ActivityAt < @to
      ORDER BY ActivityAt DESC",
      new { patientId, from, to });
  }

  public Task Add(CcmActivity a) =>
    _db.ExecuteAsync(@"
      INSERT INTO CcmActivities (PatientId, PerformedByUserId, ActivityType, ActivityAt, MinutesSpent, Notes)
      VALUES (@PatientId, @PerformedByUserId, @ActivityType, @ActivityAt, @MinutesSpent, @Notes)", a);

  public Task<int> MinutesForMonth(int patientId, DateTime monthStart)
  {
    var next = monthStart.AddMonths(1);
    return _db.ExecuteScalarAsync<int>(@"
      SELECT COALESCE(SUM(MinutesSpent), 0)
      FROM CcmActivities
      WHERE PatientId=@patientId AND ActivityAt >= @monthStart AND ActivityAt < @next",
      new { patientId, monthStart, next });
  }
}
