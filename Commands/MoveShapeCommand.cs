
using PaintApp.Shapes;

namespace PaintApp.Commands
{
    public sealed class MoveShapeCommand : ICommand
    {
        private readonly Shape _shape;

        private readonly int _dx;
        private readonly int _dy;

        public MoveShapeCommand(
            Shape shape,
            int dx,
            int dy)
        {
            _shape = shape;
            _dx = dx;
            _dy = dy;
        }

        public void Execute()
        {
            _shape.MoveBy(_dx, _dy);
        }

        public void Undo()
        {
            _shape.MoveBy(-_dx, -_dy);
        }
    }
}
