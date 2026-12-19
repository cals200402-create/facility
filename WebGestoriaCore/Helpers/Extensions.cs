using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Claims;
using Gestoria.Model;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebGestoriaCore.Helpers;

internal static class Extensions
{
	public static List<SelectListItem> toSelectList(this List<catalogogral> list, bool addEmpty)
	{
		List<SelectListItem> lstItm = list.ConvertAll((catalogogral a) => new SelectListItem
		{
			Text = a.textCatG.ToString(),
			Value = a.valCatG.ToString()
		});
		if (addEmpty)
		{
			lstItm.Insert(0, new SelectListItem
			{
				Text = "...",
				Value = ""
			});
		}
		return lstItm;
	}

	public static IEnumerable<SelectListItem> toSelectList(this IEnumerable<catalogogral> list, bool addEmpty)
	{
		return list.Select((catalogogral a) => new SelectListItem
		{
			Text = a.textCatG.ToString(),
			Value = a.valCatG.ToString()
		});
	}

	public static List<SelectListItem> toSelectList(this DataTable dt, string _text, string _value, bool addEmpty = false)
	{
		List<SelectListItem> selectList = (from row in dt.AsEnumerable()
			select new SelectListItem
			{
				Value = row[_value].ToString(),
				Text = row[_text].ToString()
			}).ToList();
		selectList.Insert(0, new SelectListItem
		{
			Value = "",
			Text = "..."
		});
		return selectList;
	}

	public static List<SelectListItem> setSelectList<T>(this List<T> list, Func<T, string> text, Func<T, string> value, bool addEmpty)
	{
		List<SelectListItem> lstItm = list.ConvertAll((T a) => new SelectListItem
		{
			Text = text(a),
			Value = value(a)
		});
		if (addEmpty)
		{
			lstItm.Insert(0, new SelectListItem
			{
				Text = "...",
				Value = ""
			});
		}
		return lstItm;
	}

	public static IEnumerable<SelectListItem> getSelectList<T>(this List<T> list, Func<T, string> text, Func<T, string> value, bool addEmpty)
	{
		IEnumerable<SelectListItem> lstItm = list.ConvertAll((T a) => new SelectListItem
		{
			Text = text(a),
			Value = value(a)
		});
		if (addEmpty)
		{
			List<SelectListItem> itemList = lstItm.ToList();
			itemList.Insert(0, new SelectListItem
			{
				Text = "...",
				Value = ""
			});
			return itemList;
		}
		return lstItm;
	}

	public static bool In<T>(this T item, params T[] items)
	{
		if (items == null)
		{
			throw new ArgumentNullException("items");
		}
		return items.Contains(item);
	}

	public static int ToInt(this string strVal)
	{
		if (!int.TryParse(strVal, out var intVal))
		{
			return 0;
		}
		return intVal;
	}

	public static Usuario getUsrSession(this ClaimsPrincipal claims)
	{
		if (claims == null)
		{
			return new Usuario();
		}
		try
		{
			int idUsuario;
			int Nivel;
			return new Usuario
			{
				IdUsuario = (int.TryParse(claims?.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier")?.Value, out idUsuario) ? idUsuario : 0),
				Username = (claims?.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name")?.Value ?? ""),
				fullName = (claims?.FindFirst("FullName")?.Value ?? ""),
				Rol = (claims?.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/role")?.Value ?? ""),
				idCartera = (int.TryParse(claims?.FindFirst("idCartera")?.Value, out Nivel) ? Nivel : 0),
				descripcionCartera = (claims?.FindFirst("nombreCartera")?.Value ?? "")
			};
		}
		catch (Exception)
		{
		}
		return new Usuario();
	}
}
