using System;
using System.Collections.Generic;

namespace ConfigurationServices.Core.Domain.Models;

public partial class ConfigStatus
{
    public int Id { get; set; }

    public string? ConfigName { get; set; }

    public bool? ConfigUpdate { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public string? UpdatedBy { get; set; }
}
