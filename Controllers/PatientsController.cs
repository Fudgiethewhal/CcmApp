using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

[Authorize]
public class PatientsController : Controller
{
  private readonly PatientRepo _patients;
  private readonly ActivityRepo _activities;

  public PatientsController(PatientRepo patients, ActivityRepo activities)
  {
    _patients = patients;
    _activities = activities;
  }

  public async Task<IActionResult> Index(string? q)
    => View(await _patients.Search(q));

  public async Task<IActionResult> Details(int id)
  {
    var patient = await _patients.Get(id);
    if (patient is null) return NotFound();

    var monthStart = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1);
    var minutes = await _activities.MinutesForMonth(id, monthStart);
    ViewBag.MonthMinutes = minutes;

    ViewBag.Activities = await _activities.ForPatient(id, monthStart, monthStart.AddMonths(1));
    return View(patient);
  }

  [HttpPost]
  public async Task<IActionResult> AddActivity(int patientId, string activityType, DateTime activityAt, int minutesSpent, string notes)
  {
    var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    await _activities.Add(new CcmActivity(
      ActivityId: 0,
      PatientId: patientId,
      PerformedByUserId: userId,
      ActivityType: activityType,
      ActivityAt: activityAt,
      MinutesSpent: minutesSpent,
      Notes: notes
    ));

    return RedirectToAction(nameof(Details), new { id = patientId });
  }
}
