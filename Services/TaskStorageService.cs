using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using TaskManager.Models;

namespace TaskManager.Services
{
    public class TaskStorageService
    {
        private readonly string _filePath;

        public TaskStorageService()
        {
            // Сохраняем в папку пользователя
            string appDataPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "TaskManager");

            if (!Directory.Exists(appDataPath))
            {
                Directory.CreateDirectory(appDataPath);
            }

            _filePath = Path.Combine(appDataPath, "tasks.json");
        }

        public void SaveTasks(IEnumerable<TaskModel> tasks)
        {
            try
            {
                var json = JsonConvert.SerializeObject(tasks, Formatting.Indented);
                File.WriteAllText(_filePath, json);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка сохранения: {ex.Message}");
            }
        }

        public List<TaskModel> LoadTasks()
        {
            try
            {
                if (File.Exists(_filePath))
                {
                    var json = File.ReadAllText(_filePath);
                    return JsonConvert.DeserializeObject<List<TaskModel>>(json) ?? new List<TaskModel>();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка загрузки: {ex.Message}");
            }

            return new List<TaskModel>();
        }
    }
}