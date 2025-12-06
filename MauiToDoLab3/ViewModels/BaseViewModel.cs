using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace MauiToDoLab3.ViewModels
{
    public class BaseViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        // Метод поднимающий событие, сообщающее об изменении свойства
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        // Сравнение старого и нового значения и запись нового значения при изменении
        protected bool SetProperty<T>(ref T storage, T value,
            [CallerMemberName] string? propertyName = null)
        {
            if (Equals(storage, value))
                return false;

            storage = value;
            OnPropertyChanged(propertyName);
            return true;
        }
    }
}

