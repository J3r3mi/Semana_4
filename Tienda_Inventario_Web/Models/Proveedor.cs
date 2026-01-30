using System;
using System.Collections.Generic;

namespace Tienda_Inventario_Web.Models;

public partial class Proveedor
{
    public int IdProveedor { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Telefono { get; set; }

    public string? Email { get; set; }

    public string? Direccion { get; set; }

    public virtual ICollection<EntradaInventario> EntradaInventarios { get; set; } = new List<EntradaInventario>();
}
