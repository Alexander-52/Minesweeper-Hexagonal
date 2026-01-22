using System;
using System.IO;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;


namespace HexagonalGridApp
{
   /* public class Record
    {
        public string Difficulty { get; set; }
        public string PlayerName { get; set; }
        public TimeSpan Time { get; set; }
        private ObservableCollection<Record> records = new ObservableCollection<Record>();

        public void AddRecord(string difficulty, TimeSpan time)
        {
            string playerName = "Player"; // В будущем можно добавить ввод имени
            records.Add(new Record { Difficulty = difficulty, PlayerName = playerName, Time = time });

            // Сохраняем рекорды в файл
            SaveRecords();
        }

        private void SaveRecords()
        {
            string path = "records.json";
            File.WriteAllText(path, JsonConvert.SerializeObject(records));
        }

        public void LoadRecords()
        {
            string path = "records.json";
            if (File.Exists(path))
            {
                records = JsonConvert.DeserializeObject<ObservableCollection<Record>>(File.ReadAllText(path))
                          ?? new ObservableCollection<Record>();
            }
        }

    }*/
}
   