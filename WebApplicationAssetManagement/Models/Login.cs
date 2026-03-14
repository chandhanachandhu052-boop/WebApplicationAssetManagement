using System;
using System.Collections.Generic;

namespace WebApplicationAssetManagement.Models;

public partial class Login
{
    public int Id { get; set; }

    public string ?Username { get; set; } = null!;

    public string? Password { get; set; } = null!;

    public string? UserType { get; set; }
}
