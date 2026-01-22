using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Windows;

namespace HexagonalGridApp
{
    public class Record
    {
        public string Difficulty { get; set; }
        public TimeSpan Time { get; set; }
    }
    partial class RecordsWindow : Window
    {
        public ObservableCollection<Record> records{get;}

        public RecordsWindow(ObservableCollection<Record> records)
        {
            InitializeComponent();
            this.records = records ?? new ObservableCollection<Record>();
            DataContext = this;
            LoadRecords();
        }

        public void AddRecord(string difficulty, TimeSpan time)
        {
            // Фильтруем записи текущего режима сложности
            var difficultyRecords = records.Where(r => r.Difficulty == difficulty).OrderBy(r => r.Time).ToList();

            // Проверяем, нужно ли добавлять новый рекорд
            if (difficultyRecords.Count < 5 || time < difficultyRecords.Last().Time)
            {
                // Удаляем худший рекорд, если их уже 5
                if (difficultyRecords.Count == 5)
                {
                    var worstRecord = difficultyRecords.Last();
                    records.Remove(worstRecord);
                }

                // Добавляем новый рекорд
                records.Add(new Record { Difficulty = difficulty, Time = time });

                // Сохраняем обновлённый список
                SaveRecords();
            }
        }

        private void SaveRecords()
        {
            string path = "records.json";
            File.WriteAllText(path, JsonConvert.SerializeObject(records));
        }
        public void ResetRecords()
        {
            // Очищаем коллекцию
            records.Clear();

            // Удаляем файл с рекордами (если хотите сбрасывать и файл)
            string path = "records.json";
            if (File.Exists(path))
            {
                File.Delete(path);
            }

            // Обновляем интерфейс
            SaveRecords();
        }

        public void LoadRecords()
        {
            string path = "records.json";
            if (File.Exists(path))
            {
                var loadedRecords = JsonConvert.DeserializeObject<ObservableCollection<Record>>(File.ReadAllText(path))
                                     ?? new ObservableCollection<Record>();

                records.Clear();
                foreach (var record in loadedRecords)
                {
                    records.Add(record);
                }
            }
        }
    }
}

