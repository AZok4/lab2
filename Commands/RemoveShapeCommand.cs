
using PaintApp.Shapes;

namespace PaintApp.Commands
{
    public sealed class RemoveShapeCommand : ICommand
    {
        private readonly PaintApp.Drawing.Drawing _drawing;
        private readonly Shape _shape;

        public RemoveShapeCommand(
            PaintApp.Drawing.Drawing drawing,
            Shape shape)
        {
            _drawing = drawing;
            _shape = shape;
        }

        public void Execute()
        {
            _drawing.Remove(_shape);
        }

        public void Undo()
        {
            _drawing.Add(_shape);
        }
    }
}
