using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Authorize(Roles="Admin,Billing")]
public class BillingController : Controller
{
  private readonly BillingRepo _billing;
  public BillingController(BillingRepo billing) => _billing = billing;

  public async Task<IActionResult> Month(string? month)
  {
    // month format: yyyy-MM (optional)
    DateTime monthStart;
    if (!string.IsNullOrWhiteSpace(month) && DateTime.TryParse(month + "-01", out var parsed))
      monthStart = new DateTime(parsed.Year, parsed.Month, 1);
    else
      monthStart = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1);

    ViewBag.MonthStart = monthStart;
    var report = await _billing.GetMonthReport(monthStart);
    return View(report);
  }
}
