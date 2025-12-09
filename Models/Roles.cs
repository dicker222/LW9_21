using System;

namespace task6.Models;

[Flags]
public enum Roles
{
    None = 0,
    User = 1,
    Admin = 2
}