using System;
using System.Collections.Generic;

namespace ConfigurationServices.Core.Domain.Models;

public partial class FieldOption
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public string? Value { get; set; }
}
