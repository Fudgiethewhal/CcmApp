using System;  
using CcmApp.Models;


namespace CcmApp.Models;

public record Patient(
    int PatientId,
    string FirstName,
    string LastName,
    DateTime? Dob,
    string? MedicareId,
    string? Phone,
    string? Address1,
    string? City,
    string? State,
    string? Zip,
    string Status
);
