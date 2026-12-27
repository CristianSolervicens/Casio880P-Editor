using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace Casio880PEditor
{
    /// <summary>
    /// Shows the Scientific Library sheet as text, laid out like the printed one.
    /// All measures are in sheet units and scaled to the window width.
    /// </summary>
    internal sealed class LibrarySheetForm : Form
    {
        private const float SheetWidth = 1152;
        private const float MaxScale = 1.1f;
        private const float SideMargin = 50;
        private const float TextLeft = 162;
        private const float ContinuationLeft = 228;
        private const float LineHeight = 38;
        private const float TitleTop = 45;
        private const float TitleWidth = 940;
        private const float SectionGap = 44;
        private const float SectionHeight = 56;

        private static readonly string[] Lines =
            LibrarySheetContent.Text.Split('\n', StringSplitOptions.RemoveEmptyEntries);

        private readonly Image _title = Properties.Resources.LibrarySheetTitle;

        public LibrarySheetForm()
        {
            Text = "CASIO FX-850P/FX-880P - Scientific Library 116";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(LogicalToDeviceUnits(740), LogicalToDeviceUnits(760));
            MinimumSize = new Size(LogicalToDeviceUnits(400), LogicalToDeviceUnits(300));
            BackColor = Color.FromArgb(250, 243, 230);
            ForeColor = Color.FromArgb(25, 25, 25);
            ShowInTaskbar = false;
            KeyPreview = true;
            DoubleBuffered = true;
            ResizeRedraw = true;
            AutoScroll = true;
            UpdateScrollSize();
        }

        private float TitleHeight => TitleWidth * _title.Height / _title.Width;

        // Always reserve room for the scroll bar, so that showing it doesn't change the scale
        private int AvailableWidth =>
            Math.Max(1, ClientSize.Width - (VScroll ? 0 : SystemInformation.VerticalScrollBarWidth));

        private float SheetScale => Math.Min(MaxScale, AvailableWidth / SheetWidth);

        protected override void OnClientSizeChanged(EventArgs e)
        {
            base.OnClientSizeChanged(e);
            UpdateScrollSize();
        }

        private void UpdateScrollSize()
        {
            int sections = Lines.Count(line => line.StartsWith('#'));
            float height = TitleTop + TitleHeight + SideMargin +
                sections * (SectionGap + SectionHeight + 14) + (Lines.Length - sections) * LineHeight;

            AutoScrollMinSize = new Size(0, (int)(height * SheetScale));
            VerticalScroll.SmallChange = Math.Max(1, (int)(LineHeight * SheetScale));
        }

        protected override void OnScroll(ScrollEventArgs se)
        {
            base.OnScroll(se);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            float scale = SheetScale;
            float left = Math.Max(0, (AvailableWidth - SheetWidth * scale) / 2);

            g.TranslateTransform(left, AutoScrollPosition.Y);
            g.ScaleTransform(scale, scale);
            g.TextRenderingHint = TextRenderingHint.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;

            using var font = new Font("Arial", 32, FontStyle.Regular, GraphicsUnit.Pixel);
            using var sectionFont = new Font("Arial", 38, FontStyle.Bold, GraphicsUnit.Pixel);
            using var brush = new SolidBrush(ForeColor);
            using var sectionBrush = new SolidBrush(BackColor);
            using var format = new StringFormat(StringFormat.GenericTypographic);
            using var centered = new StringFormat(StringFormat.GenericTypographic)
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };

            g.DrawImage(_title, (SheetWidth - TitleWidth) / 2, TitleTop, TitleWidth, TitleHeight);

            float y = TitleTop + TitleHeight;
            foreach (string rawLine in Lines)
            {
                string line = rawLine.TrimEnd('\r');

                if (line.StartsWith('#'))
                {
                    y += SectionGap;
                    var bar = new RectangleF(SideMargin, y, SheetWidth - 2 * SideMargin, SectionHeight);
                    g.FillRectangle(brush, bar);
                    g.DrawString(line[2..], sectionFont, sectionBrush, bar, centered);
                    y += SectionHeight + 14;
                    continue;
                }

                if (line.StartsWith(' '))
                {
                    g.DrawString(line.Trim(), font, brush, ContinuationLeft, y, format);
                }
                else
                {
                    g.DrawString(line[..4], font, brush, SideMargin, y, format);
                    g.DrawString(line[5..], font, brush, TextLeft, y, format);
                }
                y += LineHeight;
            }
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);

            int line = VerticalScroll.SmallChange;
            int page = Math.Max(line, ClientSize.Height - line);
            int position = -AutoScrollPosition.Y;

            switch (e.KeyCode)
            {
                case Keys.Escape: Close(); return;
                case Keys.Up: position -= line; break;
                case Keys.Down: position += line; break;
                case Keys.PageUp: position -= page; break;
                case Keys.PageDown: position += page; break;
                case Keys.Home: position = 0; break;
                case Keys.End: position = AutoScrollMinSize.Height; break;
                default: return;
            }

            AutoScrollPosition = new Point(0, Math.Max(0, position));
            Invalidate();
            e.Handled = true;
        }
    }
}
