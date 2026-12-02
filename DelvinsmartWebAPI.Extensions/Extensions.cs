using System;
using System.Text.Encodings.Web;
using System.Text.Unicode;

namespace DelvinsmartWebAPI.Extensions;

public static class Extensions
{
	public static string? AsHtmlEncodedValue(this object item, string? defaultString = null, bool allowSingleQuotes = true)
	{
		string empty = string.Empty;
		if (item == null || item.Equals(DBNull.Value))
		{
			return defaultString;
		}
		empty = item.ToString().Trim();
		TextEncoderSettings textEncoderSettings = new TextEncoderSettings();
		textEncoderSettings.AllowCharacters('+', '/', '=', ' ', '&', '@', '#', '%', '?', '~', '_', '|', '!', ':', ',', '.', '*', '$', ';', '(', ')', '[', ']');
		textEncoderSettings.AllowRange(UnicodeRanges.BasicLatin);
		HtmlEncoder htmlEncoder = HtmlEncoder.Create(textEncoderSettings);
		empty = htmlEncoder.Encode(empty);
		if (!allowSingleQuotes)
		{
			empty = empty.Replace("'", string.Empty);
		}
		return empty;
	}
}
