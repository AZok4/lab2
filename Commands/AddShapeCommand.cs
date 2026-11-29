
using PaintApp.Shapes;

namespace PaintApp.Commands
{
    public sealed class AddShapeCommand : ICommand
    {
        private readonly PaintApp.Drawing.Drawing _drawing;
        private readonly Shape _shape;

        public AddShapeCommand(
            PaintApp.Drawing.Drawing drawing,
            Shape shape)
        {
            _drawing = drawing;
            _shape = shape;
        }

        public void Execute()
        {
            _drawing.Add(_shape);
        }

        public void Undo()
        {
            _drawing.Remove(_shape);
        }
    }
}
