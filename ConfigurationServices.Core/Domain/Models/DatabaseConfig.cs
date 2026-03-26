using System;
using System.Collections.Generic;

namespace ConfigurationServices.Core.Domain.Models;

public partial class DatabaseConfig
{
    public int Id { get; set; }

    public string? DatabaseName { get; set; }

    public string? DatabaseCredentials { get; set; }

    public DateTime? CreatedTime { get; set; }

    public DateTime? UpdatedTime { get; set; }

    public string? CreatedBy { get; set; }

    public string? UpdatedBy { get; set; }
}
