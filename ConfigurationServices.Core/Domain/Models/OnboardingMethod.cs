using System;
using System.Collections.Generic;

namespace ConfigurationServices.Core.Domain.Models;

public partial class OnboardingMethod
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public string? Loa { get; set; }

    public string? MethodId { get; set; }

    public bool? NfcSupported { get; set; }

    public string? CaptureIdImage { get; set; }

    public string? ApplicableStakeHolder { get; set; }

    public string? DataCapturingMethods { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedTime { get; set; }

    public string? UpdatedBy { get; set; }

    public DateTime? UpdatedTime { get; set; }
}
