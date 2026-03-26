using System;
using System.Collections.Generic;

namespace ConfigurationServices.Core.Domain.Models;

public partial class BannerText
{
    public int Id { get; set; }

    public string? Uid { get; set; }

    public string Name { get; set; } = null!;

    public string Value { get; set; } = null!;

    public DateTime CreatedDate { get; set; }

    public DateTime UpdatedDate { get; set; }

    public string? CreatedBy { get; set; }

    public string? UpdatedBy { get; set; }
}
