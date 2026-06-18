using Newtonsoft.Json;
using System;
using System.ComponentModel;

namespace TaskManager.Models
{
    public class TaskModel : INotifyPropertyChanged
    {
        private bool _isCompleted;
        private string _text;

        [JsonIgnore] // Не сохраняем Id в JSON
        public int Id { get; set; }

        public string Text
        {
            get => _text;
            set
            {
                _text = value;
                OnPropertyChanged(nameof(Text));
            }
        }

        public DateTime CreatedAt { get; set; }

        public bool IsCompleted
        {
            get => _isCompleted;
            set
            {
                if (_isCompleted != value)
                {
                    _isCompleted = value;
                    OnPropertyChanged(nameof(IsCompleted));
                }
            }
        }

        public TaskModel()
        {
            // Пустой конструктор для десериализации
        }

        public TaskModel(string text)
        {
            Text = text;
            CreatedAt = DateTime.Now;
            IsCompleted = false;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}