using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

public static class HighScoreManager
{
    private static List<HighScoreEntry> highScores = new List<HighScoreEntry>();
    private const string HIGH_SCORE_FILE = "sudoku_highscores.txt"; // Sử dụng tệp CSV

    public static void TaiKyLuc()
    {
        string filePath = Path.Combine(Application.StartupPath, HIGH_SCORE_FILE);
        highScores.Clear();

        if (File.Exists(filePath))
        {
            try
            {
                // Đọc tất cả các dòng từ tệp
                string[] csvLines = File.ReadAllLines(filePath);

                foreach (string line in csvLines)
                {
                    // Dùng hàm chuyển đổi từ CSV sang đối tượng HighScoreEntry
                    HighScoreEntry entry = HighScoreEntry.FromCsvString(line);
                    if (entry != null)
                    {
                        highScores.Add(entry);
                    }
                }
                //xắp xếp
                highScores = highScores
                 .OrderByDescending(h => HighScoreEntry.GetDifficultyRank(h.DoKho)) // Khó trước
                 .ThenBy(h => h.ThoiGianHoanThanh)                                // Nhanh nhất trước
                 .ThenByDescending(h => h.NgayLapKyLuc)
                 .ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải kỷ lục: {ex.Message}", "Lỗi Tải File");
                highScores = new List<HighScoreEntry>();
            }
        }
    }
    public static bool CanRecordBeSaved(TimeSpan newTime, int difficulty)
    {
        TaiKyLuc(); // Tải danh sách đã được sắp xếp

        string difficultyName = HighScoreEntry.TenDoKho(difficulty);

        // Lọc ra TẤT CẢ kỷ lục chỉ cho độ khó hiện tại (danh sách này vẫn đang được sắp xếp)
        var filteredScores = highScores.Where(s => s.DoKho == difficultyName)
                                       .ToList();

        // Trường hợp 1: Danh sách chưa đủ 10 -> Luôn được lưu
        if (filteredScores.Count < 10)
        {
            return true;
        }

        // Trường hợp 2: Đã đủ 10 -> Kiểm tra có tốt hơn vị trí thứ 10 ([9])
        if (newTime < filteredScores[9].ThoiGianHoanThanh)
        {
            return true;
        }

        return false;
    }

    public static void LuuKyLuc()
    {
        string filePath = Path.Combine(Application.StartupPath, HIGH_SCORE_FILE);
        try
        {
            // Đảm bảo danh sách được sắp xếp trước khi lưu
            highScores = highScores
             .OrderByDescending(h => HighScoreEntry.GetDifficultyRank(h.DoKho))
             .ThenBy(h => h.ThoiGianHoanThanh)
             .ThenByDescending(h => h.NgayLapKyLuc)
             .ToList();

            // Chuyển đổi List<HighScoreEntry> thành List<string> (dòng CSV)
            List<string> linesToSave = highScores.Select(h => h.ToCsvString()).ToList();

            // Ghi tất cả các dòng vào tệp
            File.WriteAllLines(filePath, linesToSave);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi khi lưu kỷ lục: {ex.Message}", "Lỗi Lưu File");
        }
    }

    public static void ThemKyLuc(HighScoreEntry newScore)
    {
        TaiKyLuc(); // Tải dữ liệu cũ
        highScores.Add(newScore); // Thêm kỷ lục mới
        LuuKyLuc(); // Lưu toàn bộ danh sách đã cập nhật
    }

    public static void HienThiKyLuc()
    {
        TaiKyLuc(); // Đảm bảo danh sách highScores đã được tải và sắp xếp ưu tiên Độ khó > Thời gian > Ngày.

        if (!highScores.Any())
        {
            MessageBox.Show("Chưa có kỷ lục nào được ghi nhận!", "Bảng Kỷ Lục");
            return;
        }

        StringBuilder sb = new StringBuilder();
        sb.AppendLine("🏆 BẢNG KỶ LỤC SUDOKU 🏆");

        // Lấy 10 kỷ lục đứng đầu TỔNG THỂ (đã được sắp xếp ưu tiên Khó > Nhanh nhất)
        var top10Scores = highScores.Take(10);

        sb.AppendLine("\n=====================================");
        sb.AppendLine($"⭐ XẾP HẠNG   ⭐");
        sb.AppendLine("----------------------------------------------------------");

        // Tiêu đề cột: Thêm cột Độ Khó vào để người chơi biết kỷ lục này thuộc chế độ nào
        sb.AppendLine($"{"#",-3} | {"Độ Khó",-12} | {"Thời gian",-10} | {"Người chơi",-15}");
        sb.AppendLine("----------------------------------------------------------");

        int rank = 1;
        foreach (var score in top10Scores)
        {
            // Định dạng và thêm dữ liệu vào chuỗi, bao gồm cả độ khó
            sb.AppendLine($"{rank,-3} | {score.DoKho,-12} | {score.ThoiGianHoanThanhString,-10} | {score.TenNguoiChoi,-15}");
            rank++;
        }

        // Hiển thị kết quả bằng hộp thoại MessageBox
        MessageBox.Show(sb.ToString(), "Bảng Kỷ Lục ", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}