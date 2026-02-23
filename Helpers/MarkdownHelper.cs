using System;
using System.Text.RegularExpressions;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Text;
using Windows.UI.Text;

namespace AirDesktop.Helpers
{
    public static class MarkdownHelper
    {
        // XAML tarafında metni dinleyecek özel bir özellik tanımlıyoruz
        public static readonly DependencyProperty TextProperty =
            DependencyProperty.RegisterAttached(
                "Text",
                typeof(string),
                typeof(MarkdownHelper),
                new PropertyMetadata(string.Empty, OnTextChanged));

        public static string GetText(DependencyObject obj) => (string)obj.GetValue(TextProperty);
        public static void SetText(DependencyObject obj, string value) => obj.SetValue(TextProperty, value);

        // Metin her değiştiğinde veya yüklendiğinde bu metot tetiklenir
        private static void OnTextChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is TextBlock textBlock)
            {
                textBlock.Inlines.Clear(); // Eski metni temizle
                string markdown = e.NewValue as string ?? string.Empty;
                ParseMarkdown(textBlock, markdown);
            }
        }

        private static void ParseMarkdown(TextBlock textBlock, string markdown)
        {
            // Metni satır satır ayır
            string[] lines = markdown.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i];
                bool isHeader = false;
                double fontSize = textBlock.FontSize;
                FontWeight fontWeight = textBlock.FontWeight;

                // Başlık kontrolleri (###, ##, #)
                if (line.StartsWith("### "))
                {
                    line = line.Substring(4);
                    fontSize += 2;
                    fontWeight = FontWeights.SemiBold;
                    isHeader = true;
                }
                else if (line.StartsWith("## "))
                {
                    line = line.Substring(3);
                    fontSize += 4;
                    fontWeight = FontWeights.Bold;
                    isHeader = true;
                }
                else if (line.StartsWith("# "))
                {
                    line = line.Substring(2);
                    fontSize += 6;
                    fontWeight = FontWeights.ExtraBold;
                    isHeader = true;
                }
                // Madde işareti kontrolü
                else if (line.StartsWith("- ") || line.StartsWith("* "))
                {
                    line = " • " + line.Substring(2);
                }

                if (isHeader)
                {
                    textBlock.Inlines.Add(new Run { Text = line, FontSize = fontSize, FontWeight = fontWeight });
                }
                else
                {
                    ParseLine(textBlock, line); // Kalın, italik ve kod için satırı analiz et
                }

                // Son satır değilse alt satıra geç (LineBreak)
                if (i < lines.Length - 1)
                {
                    textBlock.Inlines.Add(new LineBreak());
                }
            }
        }

        private static void ParseLine(TextBlock textBlock, string line)
        {
            // Regex: **kalın** VEYA *italik* VEYA `kod` formatlarını bulur
            string pattern = @"(\*\*(.*?)\*\*)|(\*(.*?)\*)|(`(.*?)`)";
            var matches = Regex.Matches(line, pattern);
            
            int currentIndex = 0;
            foreach (Match match in matches)
            {
                // İşaretler arasındaki normal metni ekle
                if (match.Index > currentIndex)
                {
                    textBlock.Inlines.Add(new Run { Text = line.Substring(currentIndex, match.Index - currentIndex) });
                }

                if (match.Groups[1].Success) // **Kalın** (Bold)
                {
                    var bold = new Bold();
                    bold.Inlines.Add(new Run { Text = match.Groups[2].Value });
                    textBlock.Inlines.Add(bold);
                }
                else if (match.Groups[3].Success) // *İtalik* (Italic)
                {
                    var italic = new Italic();
                    italic.Inlines.Add(new Run { Text = match.Groups[4].Value });
                    textBlock.Inlines.Add(italic);
                }
                else if (match.Groups[5].Success) // `Satıriçi Kod`
                {
                    textBlock.Inlines.Add(new Run 
                    { 
                        Text = match.Groups[6].Value, 
                        FontFamily = new FontFamily("Consolas") // Kodu yazılımcı fontuyla göster
                    });
                }

                currentIndex = match.Index + match.Length;
            }

            // Satırın sonunda kalan son normal metni ekle
            if (currentIndex < line.Length)
            {
                textBlock.Inlines.Add(new Run { Text = line.Substring(currentIndex) });
            }
        }
    }
}