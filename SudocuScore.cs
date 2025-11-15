using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Globalization;

namespace Sudoku
{
    internal class SudokuScore
    {
        // Tên file lưu kỷ lục 
        public const string HighScoreFileName = "sudoku_scores.txt";

        //  Đường dẫn tương đối tới file 
        public static readonly string HighScoreFilePath =
            Path.Combine(".", HighScoreFileName);
        // Lưu kỷ lục theo độ khó 
        private static Dictionary<int, TimeSpan> bestTimes = new Dictionary<int, TimeSpan>();

        // Thiết lập mặc định
        private static void InitializeDefaultScores()
        {
            bestTimes.Clear();
            bestTimes[35] = TimeSpan.MaxValue; // Dễ
            bestTimes[45] = TimeSpan.MaxValue; // Trung bình
            bestTimes[55] = TimeSpan.MaxValue; // Khó
        }

        //Tải kỷ lục từ file
        public static void Load()
        {
            bestTimes.Clear();

            if (!File.Exists(HighScoreFilePath))
            {
                InitializeDefaultScores();
                return;
            }

            try
            {
                string[] lines = File.ReadAllLines(HighScoreFilePath);
                foreach (string line in lines)
                {
                    string[] parts = line.Split(':');
                    if (parts.Length == 2 &&
                        int.TryParse(parts[0], out int difficulty) &&
                        double.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out double totalSeconds))
                    {
                        bestTimes[difficulty] = TimeSpan.FromSeconds(totalSeconds);
                    }
                }
            }
            catch
            {
                InitializeDefaultScores();
            }

            if (!bestTimes.ContainsKey(35)) bestTimes[35] = TimeSpan.MaxValue;
            if (!bestTimes.ContainsKey(45)) bestTimes[45] = TimeSpan.MaxValue;
            if (!bestTimes.ContainsKey(55)) bestTimes[55] = TimeSpan.MaxValue;
        }

        // Lưu kỷ lục ra file 
        public static void Save()
        {
            try
            {
                StringBuilder content = new StringBuilder();
                foreach (var pair in bestTimes)
                {
                    double totalSeconds = pair.Value.TotalSeconds;
                    content.AppendLine($"{pair.Key}:{totalSeconds.ToString(CultureInfo.InvariantCulture)}");
                }

                File.WriteAllText(HighScoreFilePath, content.ToString(), Encoding.UTF8);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Lỗi lưu High Score: {ex.Message}");
            }
        }

        //  Lấy kỷ lục của độ khó
        public static TimeSpan GetBestTime(int difficulty)
        {
            if (bestTimes.ContainsKey(difficulty))
                return bestTimes[difficulty];
            return TimeSpan.MaxValue;
        }

        // Cập nhật kỷ lục mới 
        public static bool TryUpdateScore(int difficulty, TimeSpan newTime)
        {
            if (!bestTimes.ContainsKey(difficulty))
            {
                bestTimes[difficulty] = newTime;
                Save();
                return true;
            }

            if (newTime < bestTimes[difficulty])
            {
                bestTimes[difficulty] = newTime;
                Save();
                return true;
            }

            return false;
        }

    }

}
