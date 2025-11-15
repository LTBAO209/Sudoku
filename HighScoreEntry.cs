using System;

public class HighScoreEntry
{
    public string TenNguoiChoi { get; set; }
    public string DoKho { get; set; } // Tên mức độ
    public TimeSpan ThoiGianHoanThanh { get; set; }
    public DateTime NgayLapKyLuc { get; set; }

    private const string Separator = "|";

    public string ToCsvString()
    {
        return $"{TenNguoiChoi}{Separator}{DoKho}{Separator}{ThoiGianHoanThanh.TotalSeconds}{Separator}{NgayLapKyLuc:yyyy-MM-dd HH:mm:ss}";
    }

    public static HighScoreEntry FromCsvString(string csvLine)
    {
        string[] parts = csvLine.Split(new[] { Separator }, StringSplitOptions.None);
        if (parts.Length != 4) return null;

        double totalSeconds;
        DateTime recordDate;

        if (!double.TryParse(parts[2], out totalSeconds)) return null;
        if (!DateTime.TryParse(parts[3], out recordDate)) return null;

        return new HighScoreEntry
        {
            TenNguoiChoi = parts[0],
            DoKho = parts[1],
            ThoiGianHoanThanh = TimeSpan.FromSeconds(totalSeconds),
            NgayLapKyLuc = recordDate
        };
    }

    public string ThoiGianHoanThanhString => ThoiGianHoanThanh.ToString(@"hh\:mm\:ss");

    // HÀM CHUYỂN ĐỔI SỐ Ồ TRỐNG THÀNH TÊN ĐỘ KHÓ
    public static string TenDoKho(int difficultyValue)
    {
        switch (difficultyValue)
        {
            case  35: return "Dễ";
            case 45: return "Trung bình";
            case 55: return "Khó";
            default: return "Không xác định";
        }
    }

    // HÀM XẾP HẠNG ĐỘ KHÓ 
    public static int GetDifficultyRank(string difficultyName)
    {
        switch (difficultyName)
        {
            case "Khó":
                return 3;
            case "Trung bình":
                return 2;
            case "Dễ":
                return 1;
            default:
                return 0;
        }
    }
}