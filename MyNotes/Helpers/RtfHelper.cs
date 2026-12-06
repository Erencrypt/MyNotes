using Microsoft.UI.Text;
using Microsoft.UI.Xaml.Controls;

namespace MyNotes.Helpers
{
    /// <summary>
    /// Converts note content (RTF) to the plain text stored in <c>Note.PlainText</c>.
    /// Uses a RichEditBox for decoding, so it must run on the UI thread.
    /// </summary>
    public static class RtfHelper
    {
        public static string ToPlainText(string? content)
        {
            if (string.IsNullOrWhiteSpace(content))
            {
                return string.Empty;
            }

            if (!content.StartsWith("{\\rtf", StringComparison.Ordinal))
            {
                // Already plain text.
                return Normalize(content);
            }

            var reb = new RichEditBox();
            reb.Document.SetText(TextSetOptions.FormatRtf, content);
            reb.Document.GetText(TextGetOptions.NoHidden, out string plainText);
            return Normalize(plainText);
        }

        /// <summary>Normalizes line endings and tabs while preserving paragraph breaks.</summary>
        public static string Normalize(string? text)
            => (text ?? string.Empty)
                .Replace("\r\n", "\n")
                .Replace('\r', '\n')
                .Replace('\t', ' ')
                .Trim();
    }
}
