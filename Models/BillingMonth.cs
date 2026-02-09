using System;  
using CcmApp.Models;

namespace CcmApp.Models;

public record BillingMonth(
  int BillingMonthId, 
  int PatientId, 
  DateTime MonthStart, 
  string CptCode, 
  string Status
  );