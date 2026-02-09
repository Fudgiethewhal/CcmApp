using System;
using CcmApp.Models;


namespace CcmApp.Models;

public record CcmActivity(
  int ActivityId, 
  int PatientId, 
  int PerformedByUserId, 
  string ActivityType, 
  DateTime ActivityAt,
  int MinutesSpent, 
  string Notes
  );