using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Media;
using System.IO;

namespace Sudoku
{
    public partial class Form1 : Form
    {
        //mảng 2 chiều chứa các số
        private TextBox[,] cells = new TextBox[9, 9];
        private TableLayoutPanel tablePanel;
        private Timer gameTimer;
        private DateTime startTime;
        private int currentDifficulty = 35;
        private bool isPaused = false; // Biến theo dõi trạng thái tạm dừng
        private TimeSpan timeElapsed;   // Biến lưu trữ thời gian đã chơi
        private Color defaultUserColor = Color.Black;
        private Color conflictColor = Color.Red;
        private Color correctColor = Color.Green;       // Màu xanh lá cho số đúng
        private int errorCount = 0;                     // Bộ đếm lỗi
        private const int MAX_ERRORS = 3;               // Giới hạn lỗi
        private int[,] solutionBoard;                    // Lời giải đúng
        
        private SoundPlayer backgroundMusicPlayer;
        public Form1()
        {
            InitializeComponent();
            this.Text = "Sudoku";

            TaoTableLayoutPanel();
            TaoCacOTextBox();

            InitializeTimer();

            InitializeMusic();

            

            timeElapsed = TimeSpan.Zero;
            //sự kiện chọn độ khó trong ComboBox
            this.cbxDifficulty.SelectedIndexChanged += new EventHandler(this.cbxDifficulty_SelectedIndexChanged);

            //cho độ khó ban đầu dựa trên giá trị mặc định của ComboBox
            if (cbxDifficulty.SelectedItem !=null)
            {
                string selected = cbxDifficulty.SelectedItem.ToString();
                currentDifficulty = DoKho(selected);
            }
            else
            {
                // Đặt độ khó mặc định nếu chưa có mục nào được chọn
                currentDifficulty = DoKho("Dễ"); // Hoặc giá trị mặc định khác
            }
            TaoGameMoi(null, null);
            this.FormClosing += Form1_FormClosing;

        }
        private void UpdateErrorDisplay()
        {
            // Đảm bảo Label lblErrorCounter đã được tạo trong Form Designer
            lblErrorCounter.Text = $"Lỗi: {errorCount} / {MAX_ERRORS}";

            // Đổi màu Label nếu đạt giới hạn lỗi (hoặc không)
            lblErrorCounter.ForeColor = errorCount >= MAX_ERRORS ? Color.Red : Color.Black;
        }
        private void EndGame(bool won)
        {
            StopGameTimer();

            // Vô hiệu hóa tất cả các ô nhập và các nút điều khiển
            EnableInput(false);
            btnKtra.Enabled = false;
            button1.Enabled = false;

            if (won)
            {
                // 1. KIỂM TRA ĐIỀU KIỆN LỌT TOP 10
                if (HighScoreManager.CanRecordBeSaved(timeElapsed, currentDifficulty))
                {
                    // 🎉 LỌT TOP 10: YÊU CẦU NHẬP TÊN và lưu

                    PlayCustomSound("win.wav");

                    // HIỂN THỊ HỘP THOẠI NHẬP TÊN VÀ LƯU VÀO BIẾN
                    string playerName = Prompt.ShowDialog(
                        "Chúc mừng! Bạn đã lập kỷ lục mới!\nVui lòng nhập tên bạn để lưu kỷ lục:",
                        "Nhập tên Kỷ lục"
                    );

                    // Tạo đối tượng kỷ lục mới
                    HighScoreEntry newScore = new HighScoreEntry
                    {
                        TenNguoiChoi = string.IsNullOrWhiteSpace(playerName) ? "Ẩn danh" : playerName,
                        DoKho = HighScoreEntry.TenDoKho(currentDifficulty),
                        ThoiGianHoanThanh = timeElapsed,
                        NgayLapKyLuc = DateTime.Now
                    };

                    HighScoreManager.ThemKyLuc(newScore);
                    HighScoreManager.HienThiKyLuc();
                }
                else
                {
                    // 🙁 KHÔNG LỌT TOP 10: Chỉ thông báo thắng đơn thuần
                    PlayCustomSound("win.wav");
                    MessageBox.Show("Chúc mừng bạn đã thắng!", "Hoàn Thành", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else // Thua (errorCount >= MAX_ERRORS)
            {
                PlayCustomSound("error.wav");
                MessageBox.Show($"Bạn đã sai {MAX_ERRORS} lần. GAME OVER!", "Bạn Thua", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }
        private void TaoTableLayoutPanel()
        {
            tablePanel = new TableLayoutPanel();
            tablePanel.ColumnCount = 9;
            tablePanel.RowCount = 9;
            

            tablePanel.Size = new Size(360, 360);  //kích thước lưới
            tablePanel.Location = new Point(20, 20);

            tableLayoutPanel.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
            for(int i = 0; i < 9; i++) 
            {
                tablePanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,40));
                tablePanel.RowStyles.Add(new RowStyle(SizeType.Absolute,40));
            }
            
            this.Controls.Add(tablePanel);
        }
        private void TaoCacOTextBox()
        {
            for (int i = 0; i < 9; i++)
            {
                for (int j = 0; j < 9; j++)
                {

                    TextBox cell = new TextBox();
                    cell.TextAlign = HorizontalAlignment.Center;
                    cell.Font = new Font("Arial", 18, FontStyle.Bold);
                    cell.Dock = DockStyle.Fill;
                    cell.MaxLength = 1;
                    cell.BorderStyle = BorderStyle.None;
                    cell.Multiline = true;

                    // Thiết lập viền để phân biệt ô textBox
                    cell.BorderStyle = BorderStyle.FixedSingle;
                    if (i % 3 == 0) cell.Margin = new Padding(cell.Margin.Left, 3, cell.Margin.Right, cell.Margin.Bottom);
                    if (j % 3 == 0) cell.Margin = new Padding(3, cell.Margin.Top, cell.Margin.Right, cell.Margin.Bottom);
                    if (i % 3 == 2) cell.Margin = new Padding(cell.Margin.Left, cell.Margin.Top, cell.Margin.Right, 3);
                    if (j % 3 == 2) cell.Margin = new Padding(cell.Margin.Left, cell.Margin.Top, 3, cell.Margin.Bottom);

                    cell.Margin = new Padding(1); // Padding(left, top, right, bottom)

                    // 1. Tăng lề TRÊN (cho hàng 0, 3, 6)
                    if (i % 3 == 0)
                    {
                        // Tăng lề trên lên 3 (giữ nguyên các lề khác)
                        cell.Margin = new Padding(cell.Margin.Left, 3, cell.Margin.Right, cell.Margin.Bottom);
                    }

                    // 2. Tăng lề TRÁI (cho cột 0, 3, 6)
                    if (j % 3 == 0)
                    {
                        // Tăng lề trái lên 3 (giữ nguyên các lề khác)
                        cell.Margin = new Padding(3, cell.Margin.Top, cell.Margin.Right, cell.Margin.Bottom);
                    }
                    cell.KeyPress += Cell_KeyPress; //  sự kiện nhập số
                    cell.TextChanged += Cell_TextChanged;
                    cells[i, j] = cell;
                    tableLayoutPanel.Controls.Add(cell, j, i);
                }
            }
        }
        private void InitializeMusic()
        {
            try
            {
                // Tạo đường dẫn tương đối đến file nhạc (giả sử nằm trong thư mục chạy .EXE)
                string musicPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "14.-Anh-Đã-Ổn-Hơn-RPT-MCK-99-the-album-MCK-__-Nger.wav  ");

                backgroundMusicPlayer = new SoundPlayer(musicPath);

                // Phát nhạc lặp lại (PlayLooping)
                backgroundMusicPlayer.PlayLooping();
            }
            catch (Exception ex)
            {
                // Thông báo lỗi nếu không tìm thấy file
                System.Diagnostics.Debug.WriteLine($"Lỗi tải hoặc phát nhạc: {ex.Message}");
            }
        }

        
        //hàm chỉ cho phép nhập số từ 1-9
        private void Cell_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Cho phép Backspace (xóa)
            if (e.KeyChar == (char)Keys.Back)
            {
                e.Handled = false;
                return;
            }

            // Chặn ký tự không phải số và số '0'
            if (!char.IsDigit(e.KeyChar) || e.KeyChar == '0')
            {
                e.Handled = true;
            }
        }
        private void TaoGameMoi(object sender, EventArgs e)
        {
            
            //xoá all các ô
            foreach (var cell in cells)
            {
                cell.Text = "";
                cell.ReadOnly = false;
                cell.ForeColor = Color.Black;
                cell.BackColor = SystemColors.Window;
            }
            // Reset trạng thái lỗi và cập nhật hiển thị
            errorCount = 0;
           
            UpdateErrorDisplay();
            //độ khó
            int[,] initialBoard = SudokuGenerator.Generate(currentDifficulty, out solutionBoard);


            // Hiển thị các số cố định lên giao diện
            for (int i = 0; i < 9; i++)
            {
                for (int j = 0; j < 9; j++)
                {
                    if (initialBoard[i, j] != 0)
                    {
                        cells[i, j].Text = initialBoard[i, j].ToString();
                        cells[i, j].ReadOnly = true;
                        cells[i, j].BackColor = Color.LightGray;
                        cells[i,j].Enabled = false;
                    }
                    
                }
            }
            isPaused = false;
            button1.Text = "Tạm dừng";
            timeElapsed = TimeSpan.Zero; // Đặt lại thời gian
            lblTime.Text = "Time: 00:00:00";
            EnableInput(true);
            StartGameTimer();
            this.btnKtra.Enabled = true;   // <--- KÍCH HOẠT LẠI NÚT KIỂM TRA
            this.button1.Enabled = true;   // <--- KÍCH HOẠT LẠI NÚT TẠM DỪNG
        }

        

        private void btnKtra_Click(object sender, EventArgs e)
        {
            
            int[,] currentBoard = LayDuLieuTuUI();
            bool isComplete = true;

            // 1. Đọc dữ liệu từ TextBox vào mảng
            for (int i = 0; i < 9; i++)
            {
                for (int j = 0; j < 9; j++)
                {
                    if (string.IsNullOrEmpty(cells[i, j].Text))
                    {
                        currentBoard[i, j] = 0;
                        isComplete = false; // Bảng chưa đầy đủ
                    }
                    else
                    {
                        // Giả sử người dùng chỉ nhập số hợp lệ
                        currentBoard[i, j] = int.Parse(cells[i, j].Text);
                    }
                }
            }

            if (!isComplete)
            {
                MessageBox.Show("Vui lòng điền đầy đủ tất cả các ô.", "Chưa Hoàn Thành",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Kiểm tra tính hợp lệ của bảng đã điền đầy đủ
            if (IsBoardValid(currentBoard))
            {
                EndGame(true);
            }
            else
            {
                PlayCustomSound("error.wav");
                MessageBox.Show("Bảng Sudoku chưa chính xác. Vui lòng kiểm tra lại.", "Sai",
                                     MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        // ktra tính hợp lệ của một ma trận 9x9 đã điền đầy đủ
        private bool IsBoardValid(int[,] board)
        {
            //ktra 9 hàng(cột)
            for (int i = 0;i < 9; i++)
            {   
                //ktra hàng
                if (!IsUnitValid(board, i, true))
                return false;

                //ktra cột
                if (!IsUnitValid(board, i, false))
                return false;
            }

            //ktra khối 3x3
            for (int row = 0; row < 9; row+=3)
            {
                for(int col = 0; col < 9; col += 3)
                {
                    if(!IsBlockValid(board, row, col)) return false;
                }
            }
            return true;
        }
        private int[,] LayDuLieuTuUI()
        {
            int[,] board = new int[9, 9];
            for (int i = 0; i < 9; i++)
            {
                for (int j = 0; j < 9; j++)
                {
                    if (string.IsNullOrEmpty(cells[i, j].Text))
                    {
                        board[i, j] = 0;
                    }
                    else if (int.TryParse(cells[i, j].Text, out int value))
                    {
                        board[i, j] = value;
                    }
                    // Nếu nhập ký tự không phải số (dù đã chặn ở KeyPress)
                    else
                    {
                        board[i, j] = 0;
                    }
                }
            }
            return board;
        }

        //ktra hàng(cột) 
        private bool IsUnitValid(int[,] board,int index,bool IsRow)
        {
            //dsach đánh dấu các số từ 1-9
            bool[] seen = new bool[10];

            //duyệt qua các 9 ô của hàng(cột)
            for(int i = 0; i < 9; i++)
            {   
                //lấy số tuỳ vào đang ktra hàng hay cột IsRow(true)->ktra hàng và ngc lại
                int num = IsRow ? board[index,i] : board[i,index];
                if (num != 0)
                {
                    //nếu seen[num]=true nghĩa là đã có số này rồi
                    if (seen[num]) return false; //đã có số này r

                    //nếu chưa có, đánh dấu seen[num]=true
                    seen[num]=true; 
                }
            }
            //ktra hết 9 ô mà ko có số nào trùng thì hợp lệ
            return true;
        }

        //ktra khối 3x3
        private bool IsBlockValid(int[,] board,int StartRow, int StartCol)
        {
            //hoạt động như hàm IsUnitValid
            bool[] seen = new bool[10];
            
            for(int i = 0; i < 3; i++)
            {
                for(int j = 0; j <3; j++)
                {
                    int num = board[StartRow + i, StartCol + j];

                    if (num != 0)
                    {
                        if (seen[num]) return false;
                        seen[num] = true;
                    }
                }
            }
            return true;
        }

        

        private void btnTaoMoi_Click(object sender, EventArgs e)
        {
            TaoGameMoi(sender, e);
            backgroundMusicPlayer.PlayLooping();
        }
        private void PlayCustomSound(string fileName)
        {
            // fileName là tên file (ví dụ: "correct.wav")

            // Đường dẫn này tìm file trong thư mục Debug/Release
            string soundPath = System.IO.Path.Combine(Application.StartupPath, fileName);

            if (System.IO.File.Exists(soundPath))
            {
                try
                {
                    SoundPlayer player = new SoundPlayer(soundPath);
                    player.Play();
                }
                catch (Exception ex)
                {
                    // Xử lý lỗi nếu file không phát được
                    MessageBox.Show("Lỗi phát âm thanh: " + ex.Message, "Lỗi");
                }
            }
            else
            {
                // Thông báo nếu không tìm thấy file
                System.Diagnostics.Debug.WriteLine($"File âm thanh không tìm thấy: {soundPath}");
                SystemSounds.Beep.Play(); // Phát âm thanh mặc định dự phòng
            }
        }

        private int DoKho(string difficult)
        {
            
            switch (difficult)
            {
                case "Dễ":
                    return 35; 
                case "Trung bình":
                    return 45; 
                case "Khó":
                    return 55; 
                default:
                    return 0; 
            }
        }

        //nút đổi độ khó
        private void cbxDifficulty_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selected = cbxDifficulty.SelectedItem.ToString();
            currentDifficulty = DoKho(selected);

            TaoGameMoi(null, null);
        }


        // nút tạm dừng
        private void button1_Click(object sender, EventArgs e)
        {
            if (isPaused)
            {
                //tiếp tục
                isPaused = false;
                button1.Text = "Tạm dừng";
                gameTimer.Start();
                EnableInput(true);//cho nhập số
                backgroundMusicPlayer?.PlayLooping();
            }
            else
            {
                //dừng
                isPaused = true;
                button1.Text = "Tiếp tục";
                gameTimer.Stop();
                EnableInput(false);//ko cho nhập số
                backgroundMusicPlayer?.Stop();
            }
        }
        private void EnableInput(bool enable)
        {
            foreach (TextBox cell in cells)
            {
                if (cell.ReadOnly == false)
                {
                    cell.Enabled = enable;
                }
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Dừng nhạc ngay lập tức khi chuẩn bị đóng 
            if (backgroundMusicPlayer != null)
            {
                backgroundMusicPlayer.Stop();
            }

            // Lưu lại trạng thái tạm dừng trước khi hiển thị MessageBox
            bool wasPaused = isPaused;

            DialogResult result = MessageBox.Show(
                "Bạn muốn thoát game? Tiến trình hiện tại sẽ bị mất.",
                "Xác nhận Thoát Game",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.No)
            {
                // Nếu người dùng chọn KHÔNG (tiếp tục chơi), hủy thao tác đóng Form
                e.Cancel = true;

                // ✅ CODE SỬA: CHỈ PHÁT NHẠC LẠI NẾU GAME KHÔNG BỊ TẠM DỪNG TRƯỚC ĐÓ
                if (!wasPaused)
                {
                    backgroundMusicPlayer?.PlayLooping();
                }
            }
            else
            {
                // Nếu người dùng chọn CÓ (Yes), cho phép đóng Form
                backgroundMusicPlayer?.Dispose();
            }
        }

        private void InitializeTimer()
        {
            gameTimer = new Timer();
            gameTimer.Interval = 1000; // Cập nhật mỗi 1 giây (1000ms)
            gameTimer.Tick += GameTimer_Tick;
        }

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            // Dùng timeElapsed để tích lũy thời gian
            timeElapsed = timeElapsed.Add(TimeSpan.FromSeconds(1));

            // Cập nhật hiển thị giờ
            lblTime.Text = $"Time: {timeElapsed.ToString(@"hh\:mm\:ss")}";
        }

        private void StartGameTimer()
        {
            startTime = DateTime.Now;
            gameTimer.Start();
        }

        private void StopGameTimer()
        {
            gameTimer.Stop();
        }


        private void lblDifficulty_Click(object sender, EventArgs e)
        {

        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void label1_Click(object sender, EventArgs e)
        {

        }
        private void Cell_TextChanged(object sender, EventArgs e)
        {
            TextBox cell = sender as TextBox;
            if (cell == null || cell.ReadOnly || isPaused) return;

            int row = tablePanel.GetRow(cell);
            int col = tablePanel.GetColumn(cell);

            if (string.IsNullOrEmpty(cell.Text))
            {
                // Khi xóa số: CHỈ ĐẶT LẠI MÀU MẶC ĐỊNH
                cell.ForeColor = defaultUserColor;

                return;
            }

            if (int.TryParse(cell.Text, out int userInput))
            {
                int correctValue = solutionBoard[row, col];

                if (userInput == correctValue)
                {
                    // ĐÚNG: Đặt màu xanh lá
                    cell.ForeColor = correctColor;

                }
                else 
                {
                    cell.ForeColor = conflictColor; 

                    
                        errorCount++;
                        
                        UpdateErrorDisplay();

                        if (errorCount >= MAX_ERRORS)
                        {
                            EndGame(false); 
                        }
                    
                }
            }
        }
    }
}
