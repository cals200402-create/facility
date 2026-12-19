
using Microsoft.AspNetCore.Mvc.Rendering;

using Gestoria.Data.Data;
using WebGestoriaCore.Helpers;
using Gestoria.Model;
using System.Data;

namespace WebGestoriaCore.Business
{
    public static class bSelectListItem
    {
        public static List<SelectListItem> fDGInmueblesByUsuario(int periodo, int IdCartera, int IdUsuario, int Pagada, int Opcion)
        {
            DataTable lstDyn = DataSelectListItem.fDGInmueblesByUsuario(periodo, IdCartera, IdUsuario, Pagada, Opcion);
            if (lstDyn.Rows.Count > 0)
            {
                return lstDyn.toSelectList("NombreInmueble", "IdInmueble", true);
            }
            return new List<SelectListItem>() { new SelectListItem() { Value = "", Text = "..." } };
        }

        public static async Task<List<SelectListItem>> fDGInmueblesByUsuarioAsync(int periodo, int IdCartera, int IdUsuario, int Pagada, int Opcion)
        {
            DataTable lstDyn = await DataSelectListItem.FDGInmueblesByUsuarioAsync(periodo, IdCartera, IdUsuario, Pagada, Opcion);
            if (lstDyn.Rows.Count > 0)
            {
                return lstDyn.toSelectList("NombreInmueble", "IdInmueble", true);
            }
            return new List<SelectListItem>() { new SelectListItem() { Value = "", Text = "..." } };
        }

        public static List<SelectListItem> fDGClasificacionByUsuario(int periodo, int IdCartera, int IdUsuario, int Pagada, int Opcion)
        {
            var lstDyn = DataSelectListItem.fDGClasificacionByUsuario(periodo, IdCartera, IdUsuario, Pagada, Opcion);
            if (lstDyn.Rows.Count > 0)
            {
                return lstDyn.toSelectList((Opcion.In(1, 3) ? "ClasificacionGentera" : "ClasificacionDylsa"), (Opcion.In(1, 3) ? "ClasificacionGentera" : "ClasificacionDylsa"), true);
            }
            return new List<SelectListItem>() { new SelectListItem() { Value = "", Text = "..." } };
        }
        public static List<SelectListItem> fDGClasificacionTransferenciaByUsuario(int periodo, int IdCartera, int IdUsuario, int Pagada, int Opcion)
        {
            var lstDyn = DataSelectListItem.fDGClasificacionTransferenciaByUsuario(periodo, IdCartera, IdUsuario, Pagada, Opcion);
            if (lstDyn.Rows.Count > 0)
            {
                return lstDyn.toSelectList((Opcion.In(1, 3) ? "ClasificacionGentera" : "ClasificacionDylsa"),(Opcion.In(1, 3) ? "ClasificacionGentera" : "ClasificacionDylsa"), true);
            }
            return new List<SelectListItem>() { new SelectListItem() { Value = "", Text = "..." } };
        }
        public static List<SelectListItem> CgTramites()
        {
            var lstDyn = DataSelectListItem.CgTramites();
            if (lstDyn.Rows.Count > 0)
            {
                return lstDyn.toSelectList("Tramite","IdTramite", true);
            }
            return new List<SelectListItem>() { new SelectListItem() { Value = "", Text = "..." } };
        }
        public static List<SelectListItem> InmueblesByUsuario(int IdCartera, int IdUsuario)
        {
            var lstDyn = DataSelectListItem.InmueblesByUsuario(IdCartera,IdUsuario);
            if (lstDyn.Rows.Count > 0)
            {
                return lstDyn.toSelectList("NombreInmueble", "Id", true);
            }
            return new List<SelectListItem>() { new SelectListItem() { Value = "", Text = "..." } };
        }
        public static List<SelectListItem> InmuebleGetEstados(int IdUsuario)
        {
            var lstDyn = DataSelectListItem.InmuebleGetEstados(IdUsuario);
            if (lstDyn.Rows.Count > 0)
            {
                return lstDyn.toSelectList("estado","estado", true);
            }
            return new List<SelectListItem>() { new SelectListItem() { Value = "", Text = "..." } };
        }
    }
}
