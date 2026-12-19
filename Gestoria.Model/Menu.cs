using System.Collections.Generic;
using Gestoria.Model;

public class Menu
{
    public int IdMenu { get; set; }

    public string? Nombre { get; set; }

    public string? Controller { get; set; }

    public string? Action { get; set; }

    public string? Icono { get; set; }

    public int? IdPadre { get; set; }

    public int Orden { get; set; }

    public bool Activo { get; set; }

    public string Url
    {
        get
        {
            if (!((Controller ?? "#") != "#"))
            {
                return "#";
            }
            return "/" + Controller + "/" + Action;
        }
    }

    public List<Menu> Submenus { get; set; } = new List<Menu>();

    public int idUsuario { get; set; }

    public bool checkMenu { get; set; }
}