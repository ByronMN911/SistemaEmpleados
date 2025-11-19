using System;
using System.Collections.Generic;

namespace SistemaEmpleados.Models;

public partial class Cargo
{
    public int IdCargo { get; set; }

    public string NombreCargo { get; set; } = null!;

    public string? Departamento { get; set; }

    public string? Descripcion { get; set; }

    public decimal? Salario { get; set; }

    public DateOnly? FechaCreacion { get; set; }

    public virtual ICollection<Empleado> Empleados { get; set; } = new List<Empleado>();
}
