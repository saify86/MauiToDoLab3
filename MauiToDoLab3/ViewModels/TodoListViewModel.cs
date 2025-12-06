using MauiToDoLab3.Models;
using MauiToDoLab3.ViewModels;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using System.Xml.Linq;
using MauiToDoLab3.Models;

namespace MauiToDoLab3.ViewModels
{
    public class TodoListViewModel : BaseViewModel
    {
        private string _newTitle = string.Empty;

        // Коллекция задач, уведомляющая о добавлении или удалении элементов
        public ObservableCollection<TodoItem> Todos { get; } = new();

        // Текст из поля ввода
        public string NewTitle
        {
            get => _newTitle;
            set
            {
                if (SetProperty(ref _newTitle, value))
                {
                    // После изменения текста пересчитываем, можно ли нажимать кнопку добавления задачи
                    (AddTodoCommand as Command)?.ChangeCanExecute();
                }
            }
        }
        // Команды для кнопки добавления и удаления задачи
        public ICommand AddTodoCommand { get; }
        public ICommand DeleteTodoCommand { get; }

        public TodoListViewModel()
        {
            AddTodoCommand = new Command(AddTodo, CanAddTodo);
            DeleteTodoCommand = new Command<TodoItem>(DeleteTodo);
        }
        // Логика доступности кнопки добавления задачи
        private bool CanAddTodo()
            => !string.IsNullOrWhiteSpace(NewTitle);
        // Метод для добавления задачи
        private void AddTodo()
        {
            var title = NewTitle?.Trim();
            if (string.IsNullOrWhiteSpace(title))
                return;

            Todos.Add(new TodoItem
            {
                Title = title,
                IsCompleted = false
            });

            // очищаем поле и автоматически выключаем кнопку
            NewTitle = string.Empty;
        }
        // Метод для удаления задачи
        private void DeleteTodo(TodoItem? item)
        {
            if (item is null)
                return;

            if (Todos.Contains(item))
                Todos.Remove(item);
        }
    }
}

