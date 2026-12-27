namespace Casio880PEditor
{
    /// <summary>
    /// Shows one library sheet at a time, fitted to the window width with vertical scrolling
    /// </summary>
    internal sealed class LibrarySheetForm : Form
    {
        private readonly PictureBox _pictureBox = new() { SizeMode = PictureBoxSizeMode.Zoom };

        public LibrarySheetForm()
        {
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(900, 700);
            MinimumSize = new Size(300, 300);
            AutoScroll = true;
            BackColor = Color.White;
            ShowInTaskbar = false;
            KeyPreview = true;
            Controls.Add(_pictureBox);
        }

        public void ShowSheet(Image sheet, string title)
        {
            Text = title;
            _pictureBox.Image = sheet;
            AutoScrollPosition = Point.Empty;
            FitToWidth();
        }

        protected override void OnClientSizeChanged(EventArgs e)
        {
            base.OnClientSizeChanged(e);
            FitToWidth();
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Escape)
                Close();
        }

        private void FitToWidth()
        {
            if (_pictureBox.Image is not { } image)
                return;

            // Always reserve room for the scroll bar, so that showing it doesn't change the fit
            int width = ClientSize.Width - (VScroll ? 0 : SystemInformation.VerticalScrollBarWidth);
            if (width > 0)
                _pictureBox.Size = new Size(width, (int)((long)width * image.Height / image.Width));
        }
    }
}
