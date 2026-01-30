using System;
using System.Collections.Generic;

namespace Tienda_Inventario_Web.Models;

public partial class Producto
{
    public int IdProducto { get; set; }

    public string Nombre { get; set; } = null!;

    public decimal? Precio { get; set; }

    public int? Stock { get; set; }

    public int? IdCategoria { get; set; }

    public virtual ICollection<EntradaInventario> EntradaInventarios { get; set; } = new List<EntradaInventario>();

    public virtual Categoria? IdCategoriaNavigation { get; set; }
}
