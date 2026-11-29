
using PaintApp.Shapes;

namespace PaintApp.Commands
{
    public sealed class ClearDrawingCommand : ICommand
    {
        private readonly PaintApp.Drawing.Drawing _drawing;

        private readonly List<Shape> _previous = new();

        public ClearDrawingCommand(
            PaintApp.Drawing.Drawing drawing)
        {
            _drawing = drawing;
        }

        public void Execute()
        {
            _previous.Clear();

            _previous.AddRange(_drawing.Shapes);

            _drawing.Clear();
        }

        public void Undo()
        {
            _drawing.Clear();

            foreach (Shape shape in _previous)
            {
                _drawing.Add(shape);
            }
        }
    }
}
