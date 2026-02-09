using System;
using CcmApp.Models;


namespace CcmApp.Models;
public record CarePlan(
  int CarePlanId, 
  int PatientId, 
  string? Goals, 
  string? Barriers, 
  string? Interventions, 
  string? Medications,
  DateTime LastUpdatedAt, 
  int UpdatedByUserId
  );
