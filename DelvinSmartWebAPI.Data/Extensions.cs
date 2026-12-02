using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DelvinsmartWebAPI.Data;


public static class Extensions
{
	public static int AsId(this object item, int defaultId = -1)
	{
		if (item == null)
		{
			return defaultId;
		}
		if (!int.TryParse(item.ToString(), out var result))
		{
			return defaultId;
		}
		return result;
	}

	public static int AsInt(this object item, int defaultInt = 0)
	{
		if (item == null)
		{
			return defaultInt;
		}
		if (!int.TryParse(item.ToString(), out var result))
		{
			return defaultInt;
		}
		return result;
	}

	public static double AsDouble(this object item, double defaultDouble = 0.0)
	{
		if (item == null)
		{
			return defaultDouble;
		}
		if (!double.TryParse(item.ToString(), out var result))
		{
			return defaultDouble;
		}
		return result;
	}

	public static string? AsString(this object item, string? defaultString = null)
	{
		if (item == null || item.Equals(DBNull.Value))
		{
			return defaultString;
		}
		return item.ToString().Trim();
	}

	public static DateTime AsDateTime(this object item, DateTime defaultDateTime = default(DateTime))
	{
		if (item == null || string.IsNullOrEmpty(item.ToString()))
		{
			return defaultDateTime;
		}
		if (!DateTime.TryParse(item.ToString(), out var result))
		{
			return defaultDateTime;
		}
		return result;
	}

	public static bool AsBool(this object item, bool defaultBool = false)
	{
		if (item == null)
		{
			return defaultBool;
		}
		return new List<string> { "yes", "y", "true" }.Contains(item.ToString().ToLower());
	}

	public static byte[] AsByteArray(this string s)
	{
		if (string.IsNullOrEmpty(s))
		{
			return null;
		}
		return Convert.FromBase64String(s);
	}

	public static string AsBase64String(this object item)
	{
		if (item == null)
		{
			return null;
		}
		return Convert.ToBase64String((byte[])item);
	}

	public static Guid AsGuid(this object item)
	{
		try
		{
			return new Guid(item.ToString());
		}
		catch
		{
			return Guid.Empty;
		}
	}

	public static string OrderBy(this string sql, string sortExpression)
	{
		if (string.IsNullOrEmpty(sortExpression))
		{
			return sql;
		}
		return sql + " ORDER BY " + sortExpression;
	}

	public static void OrderBy(this StringBuilder sql, string sortExpression)
	{
		if (!string.IsNullOrEmpty(sortExpression))
		{
			sql.Append(" ORDER BY " + sortExpression);
		}
	}

	public static string OrderByDesc(this string sql, string sortExpression)
	{
		if (string.IsNullOrEmpty(sortExpression))
		{
			return sql;
		}
		return sql + " ORDER BY " + sortExpression + " DESC";
	}

	public static void OrderByDesc(this StringBuilder sql, string sortExpression)
	{
		if (!string.IsNullOrEmpty(sortExpression))
		{
			sql.Append(" ORDER BY " + sortExpression + " DESC");
		}
	}

	public static void Where(this StringBuilder where, string expression)
	{
		where.Append((where.Length == 0) ? " WHERE " : " AND ");
		where.Append(expression);
	}

	public static string CommaSeparate<T, U>(this IEnumerable<T> source, Func<T, U> func)
	{
		return string.Join(",", source.Select((T s) => func(s).ToString()).ToArray());
	}

	public static string CommaSeparate<T, U>(this IEnumerable<T> source, Func<T, U> func, string prefix)
	{
		return string.Join(",", source.Select((T s) => func(s).ToString().Insert(0, prefix)).ToArray());
	}

	public static string CommaSeparate(this IEnumerable<string> source, string prefix)
	{
		return string.Join(",", source.Select((string s) => s.Insert(0, prefix)).ToArray());
	}
}
