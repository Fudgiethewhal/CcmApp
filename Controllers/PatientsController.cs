using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using CcmApp.Models;
using CcmApp.Data;

namespace CcmApp.Controllers;

[Authorize]
public class PatientsController : Controller
{
    private readonly PatientRepo _patients;
    private readonly ActivityRepo _activities;
    private readonly ConsentRepo _consents;
    private readonly CarePlanRepo _carePlans;

    public PatientsController(PatientRepo patients, ActivityRepo activities, ConsentRepo consents, CarePlanRepo carePlans)
    {
        _patients = patients;
        _activities = activities;
        _consents = consents;
        _carePlans = carePlans;
    }

    public async Task<IActionResult> Index(string? q)
        => View(await _patients.Search(q));

    public async Task<IActionResult> Details(int id)
    {
        var patient = await _patients.Get(id);
        if (patient is null) return NotFound();

        var monthStart = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1);
        var monthEnd = monthStart.AddMonths(1);

        var vm = new PatientDetailsVM
        {
            Patient = patient,
            MonthMinutes = await _activities.MinutesForMonth(id, monthStart),
            MonthStartIso = monthStart.ToString("yyyy-MM-01"),
            Activities = await _activities.ForPatient(id, monthStart, monthEnd),
            Consents = await _consents.ForPatient(id),
            CarePlan = await _carePlans.GetByPatient(id)
        };

        return View(vm);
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

    [HttpPost]
    public async Task<IActionResult> AddConsent(int patientId, string consentType, DateTime consentedAt, string? notes)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        await _consents.Add(new Consent(
            ConsentId: 0,
            PatientId: patientId,
            ConsentType: consentType,
            ConsentedAt: consentedAt,
            Notes: notes,
            CreatedByUserId: userId
        ));

        return RedirectToAction(nameof(Details), new { id = patientId });
    }

    [HttpPost]
    public async Task<IActionResult> SaveCarePlan(int patientId, int? carePlanId, string? goals, string? barriers, string? interventions, string? medications)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        if (carePlanId is null || carePlanId.Value == 0)
        {
            await _carePlans.Create(patientId, goals, barriers, interventions, medications, userId);
        }
        else
        {
            await _carePlans.Update(carePlanId.Value, patientId, goals, barriers, interventions, medications, userId);
        }

        return RedirectToAction(nameof(Details), new { id = patientId });
    }
}
