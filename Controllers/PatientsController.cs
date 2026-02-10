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

    [HttpGet]
public IActionResult Create()
{
    return View(new PatientCreateVM());
}

[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Create(PatientCreateVM vm)
{
    if (string.IsNullOrWhiteSpace(vm.FirstName))
        ModelState.AddModelError(nameof(vm.FirstName), "First name is required.");
    if (string.IsNullOrWhiteSpace(vm.LastName))
        ModelState.AddModelError(nameof(vm.LastName), "Last name is required.");

    if (!ModelState.IsValid)
        return View(vm);

    var patient = new Patient(
        PatientId: 0,
        FirstName: vm.FirstName.Trim(),
        LastName: vm.LastName.Trim(),
        Dob: vm.Dob,
        MedicareId: string.IsNullOrWhiteSpace(vm.MedicareId) ? null : vm.MedicareId.Trim(),
        Phone: string.IsNullOrWhiteSpace(vm.Phone) ? null : vm.Phone.Trim(),
        Address1: string.IsNullOrWhiteSpace(vm.Address1) ? null : vm.Address1.Trim(),
        City: string.IsNullOrWhiteSpace(vm.City) ? null : vm.City.Trim(),
        State: string.IsNullOrWhiteSpace(vm.State) ? null : vm.State.Trim(),
        Zip: string.IsNullOrWhiteSpace(vm.Zip) ? null : vm.Zip.Trim(),
        Status: string.IsNullOrWhiteSpace(vm.Status) ? "Active" : vm.Status
    );

    var newId = await _patients.Create(patient);
    return RedirectToAction(nameof(Details), new { id = newId });
}

// Optional: soft-deactivate a patient
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Deactivate(int patientId)
{
    await _patients.Deactivate(patientId);
    return RedirectToAction(nameof(Index));
}


    public async Task<IActionResult> Details(int id, string? month)

{
    var patient = await _patients.Get(id);
    if (patient is null) return NotFound();

    // month format: yyyy-MM
    DateTime monthStart;
    if (!string.IsNullOrWhiteSpace(month) && DateTime.TryParse(month + "-01", out var parsed))
        monthStart = new DateTime(parsed.Year, parsed.Month, 1);
    else
        monthStart = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1);

    var monthEnd = monthStart.AddMonths(1);

    var vm = new PatientDetailsVM
    {
        Patient = patient,
        MonthMinutes = await _activities.MinutesForMonth(id, monthStart),
        MonthStartIso = monthStart.ToString("yyyy-MM-01"),
        MonthKey = monthStart.ToString("yyyy-MM"),
        Activities = await _activities.ForPatient(id, monthStart, monthEnd),
        Consents = await _consents.ForPatient(id),
        CarePlan = await _carePlans.GetByPatient(id)
    };

    return View(vm);
}


    [HttpPost]
    public async Task<IActionResult> AddActivity(int patientId, string activityType, DateTime activityAt, int minutesSpent, string notes, string? month)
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

        return RedirectToAction(nameof(Details), new { id = patientId, month });

    }

    [HttpPost]
    public async Task<IActionResult> AddConsent(int patientId, string consentType, DateTime consentedAt, string? notes, string? month)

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

        return RedirectToAction(nameof(Details), new { id = patientId, month });
    }

    [HttpPost]
    public async Task<IActionResult> SaveCarePlan(int patientId, int? carePlanId, string? goals, string? barriers, string? interventions, string? medications, string? month)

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

        return RedirectToAction(nameof(Details), new { id = patientId, month });

    }
}
