using System;
using System.Collections.Generic;

namespace SistemaEmpleados.Models;

public partial class Empleado
{
    public int IdEmpleado { get; set; }

    public string Nombre { get; set; } = null!;

    public string Apellido { get; set; } = null!;

    public string Cedula { get; set; } = null!;

    public DateOnly? FechaNacimiento { get; set; }

    public string Telefono { get; set; } = null!;

    public string Correo { get; set; } = null!;

    public string? Estado { get; set; }

    public int IdCargo { get; set; }

    public virtual Cargo oCargo { get; set; } = null!;
}
