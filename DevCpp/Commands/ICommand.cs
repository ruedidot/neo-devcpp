namespace DevCpp.Commands {
    interface ICommand {
        void Execute(object parameter = null);
        bool IsEnabled();
        bool IsChecked();
    }
}
