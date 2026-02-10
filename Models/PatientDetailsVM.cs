using System;
using CcmApp.Models;

namespace CcmApp.Models;

public class PatientDetailsVM
{
    public required Patient Patient { get; set; }
    public string MonthKey { get; set; } = ""; // yyyy-MM



    public int MonthMinutes { get; set; }
    public string MonthStartIso { get; set; } = ""; // yyyy-MM-01
    

    public IEnumerable<CcmActivity> Activities { get; set; } = Enumerable.Empty<CcmActivity>();
    public IEnumerable<Consent> Consents { get; set; } = Enumerable.Empty<Consent>();
    public CarePlan? CarePlan { get; set; }
}
