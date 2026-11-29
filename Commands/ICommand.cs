
namespace PaintApp.Commands
{
    public interface ICommand
    {
        void Execute();

        void Undo();
    }
}
