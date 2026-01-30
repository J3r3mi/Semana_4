using System;
using System.Collections.Generic;

namespace Tienda_Inventario_Web.Models;

public partial class EntradaInventario
{
    public int IdEntrada { get; set; }

    public DateOnly? Fecha { get; set; }

    public int? Cantidad { get; set; }

    public int? IdProducto { get; set; }

    public int? IdProveedor { get; set; }

    public virtual Producto? IdProductoNavigation { get; set; }

    public virtual Proveedor? IdProveedorNavigation { get; set; }
}
