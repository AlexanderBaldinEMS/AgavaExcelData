using System;
using System.Windows.Input;

namespace AgavaExcelData.ViewModel
{
    internal class DelegateCommand : ICommand
    {
        private Action<object> _execute;
        private Func<object, bool> _canExecute;

        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        public bool CanExecute(object parameter)
        {
            return _canExecute == null || _canExecute(parameter);
        }

        public void Execute(object parameter)
        {
            if (_execute != null)
                _execute(parameter);
        }

        public DelegateCommand(Action<object> execute, Func<object, bool> canExecut = null)
        {
            _execute = execute;
            _canExecute = canExecut;
        }
    }
}