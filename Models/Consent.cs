using System;  
using CcmApp.Models;  

namespace CcmApp.Models;
public record Consent(
  int ConsentId, 
  int PatientId, 
  string ConsentType,
  DateTime ConsentedAt, 
  string? Notes, 
  int CreatedByUserId
  );