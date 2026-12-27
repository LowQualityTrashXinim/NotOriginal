using System;
using System.Text.RegularExpressions;

namespace NotOriginal.Common.Utilities
{
	/// <summary>
	/// For tooltip lines that code puts together (a partner's name and its effect, a rune on a weapon). Text that is shown as written is
	/// already broken into lines in the localization file by tools/wrap_tooltips.py.
	/// </summary>
	public static class TextWrap
	{
		public const int Width = 76;

		/// <summary>Undoes the line breaks of a tooltip: a sentence that goes on is joined again, separate lines get a comma.</summary>
		public static string Join(string text) => Regex.Replace(Regex.Replace(text, @"\r?\n +", " "), @"(?<=[.!?])\r?\n", " ").Replace("\n", ", ");

		/// <summary>Breaks one line into several of about the same length, at spaces. All but the first are indented.</summary>
		public static string Wrap(string line, int width = Width) {
			// Item icons ([i:123]) take the room of about 3 letters.
			int length = Regex.Replace(line, @"\[i:[^\]]*\]", "###").Length;
			if (length <= width) return line;
			int rows = (length + width - 1) / width, target = Math.Min(width, length / rows + 8), used = 0;
			string result = "";
			foreach (string word in line.Split(' ')) {
				int size = word.StartsWith("[i:") ? 3 : word.Length;
				if (used > 0 && used + 1 + size > target) {
					result += "\n    ";
					used = 4;
				}
				else if (result.Length > 0) {
					result += " ";
					used++;
				}
				result += word;
				used += size;
			}
			return result;
		}
	}
}
