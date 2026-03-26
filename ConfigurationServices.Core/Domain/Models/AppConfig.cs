using System;
using System.Collections.Generic;

namespace ConfigurationServices.Core.Domain.Models;

public partial class AppConfig
{
    public int Id { get; set; }

    public string? OsVersion { get; set; }

    public string? LatestVersion { get; set; }

    public string? MinimumVersion { get; set; }

    public string? UpdateLink { get; set; }
}
