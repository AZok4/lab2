
using System.Drawing;
using System.Windows.Forms;

namespace PaintApp.Forms
{
    public sealed class CanvasPanel : Panel
    {
        public CanvasPanel()
        {
            DoubleBuffered = true;
            BackColor = Color.White;
            BorderStyle = BorderStyle.FixedSingle;
            Dock = DockStyle.Fill;
        }
    }
}
