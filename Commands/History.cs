using System.Collections.Generic;

namespace PaintApp.Commands
{
    public sealed class History
    {
        private readonly Stack<ICommand> _undo = new();
        private readonly Stack<ICommand> _redo = new();

        public bool CanUndo => _undo.Count > 0;
        public bool CanRedo => _redo.Count > 0;

        public void Do(ICommand command)
        {
            command.Execute();

            _undo.Push(command);
            _redo.Clear();
        }

        public void Undo()
        {
            if (_undo.Count == 0)
                return;

            ICommand command = _undo.Pop();

            command.Undo();

            _redo.Push(command);
        }

        public void Redo()
        {
            if (_redo.Count == 0)
                return;

            ICommand command = _redo.Pop();

            command.Execute();

            _undo.Push(command);
        }

        public void Reset()
        {
            _undo.Clear();
            _redo.Clear();
        }
    }
}