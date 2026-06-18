using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows.Input;
using TaskManager.Models;
using TaskManager.Services;

namespace TaskManager.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private ObservableCollection<TaskModel> _tasks;
        private string _newTaskText;
        private int _nextId = 1;
        private readonly TaskStorageService _storageService;

        public ObservableCollection<TaskModel> Tasks
        {
            get => _tasks;
            set
            {
                _tasks = value;
                OnPropertyChanged(nameof(Tasks));
                UpdateTaskCounts();
            }
        }

        public string NewTaskText
        {
            get => _newTaskText;
            set
            {
                _newTaskText = value;
                OnPropertyChanged(nameof(NewTaskText));
            }
        }

        private int _totalTasks;
        public int TotalTasks
        {
            get => _totalTasks;
            set
            {
                _totalTasks = value;
                OnPropertyChanged(nameof(TotalTasks));
            }
        }

        private int _activeTasks;
        public int ActiveTasks
        {
            get => _activeTasks;
            set
            {
                _activeTasks = value;
                OnPropertyChanged(nameof(ActiveTasks));
            }
        }

        private int _completedTasks;
        public int CompletedTasks
        {
            get => _completedTasks;
            set
            {
                _completedTasks = value;
                OnPropertyChanged(nameof(CompletedTasks));
            }
        }

        public ICommand AddTaskCommand { get; }
        public ICommand DeleteTaskCommand { get; }

        public MainViewModel()
        {
            _storageService = new TaskStorageService();
            Tasks = new ObservableCollection<TaskModel>();
            AddTaskCommand = new RelayCommand(AddTask, CanAddTask);
            DeleteTaskCommand = new RelayCommand(DeleteTask);

            // Загружаем сохраненные задачи
            LoadTasks();

            UpdateTaskCounts();
        }

        private void LoadTasks()
        {
            var savedTasks = _storageService.LoadTasks();

            if (savedTasks.Any())
            {
                // Находим максимальный Id для продолжения нумерации
                _nextId = savedTasks.Max(t => t.Id) + 1;

                foreach (var task in savedTasks)
                {
                    SubscribeToTask(task);
                    Tasks.Add(task);
                }
            }
            else
            {
                // Если нет сохраненных задач, добавляем тестовые
                AddTestTasks();
            }
        }

        private void AddTestTasks()
        {
            var task1 = new TaskModel("Изучить WPF") { Id = _nextId++ };
            var task2 = new TaskModel("Написать приложение Task Manager") { Id = _nextId++ };
            var task3 = new TaskModel("Протестировать приложение") { Id = _nextId++ };

            SubscribeToTask(task1);
            SubscribeToTask(task2);
            SubscribeToTask(task3);

            Tasks.Add(task1);
            Tasks.Add(task2);
            Tasks.Add(task3);

            SaveTasks();
        }

        private void SubscribeToTask(TaskModel task)
        {
            task.PropertyChanged += Task_PropertyChanged;
        }

        private void Task_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(TaskModel.IsCompleted) ||
                e.PropertyName == nameof(TaskModel.Text))
            {
                UpdateTaskCounts();
                SaveTasks(); // Сохраняем при изменении состояния
            }
        }

        private void AddTask(object parameter)
        {
            if (!string.IsNullOrWhiteSpace(NewTaskText))
            {
                var task = new TaskModel(NewTaskText) { Id = _nextId++ };
                SubscribeToTask(task);
                Tasks.Add(task);
                NewTaskText = string.Empty;
                UpdateTaskCounts();
                SaveTasks();
            }
        }

        private bool CanAddTask(object parameter)
        {
            return !string.IsNullOrWhiteSpace(NewTaskText);
        }

        private void DeleteTask(object parameter)
        {
            if (parameter is TaskModel task)
            {
                task.PropertyChanged -= Task_PropertyChanged;
                Tasks.Remove(task);
                UpdateTaskCounts();
                SaveTasks();
            }
        }

        private void UpdateTaskCounts()
        {
            TotalTasks = Tasks.Count;
            ActiveTasks = Tasks.Count(t => !t.IsCompleted);
            CompletedTasks = Tasks.Count(t => t.IsCompleted);
        }

        private void SaveTasks()
        {
            _storageService.SaveTasks(Tasks);
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class RelayCommand : ICommand
    {
        private readonly Action<object> _execute;
        private readonly Func<object, bool> _canExecute;

        public RelayCommand(Action<object> execute, Func<object, bool> canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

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
            _execute(parameter);
        }
    }
}