using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Sudoku
{
    public partial class MainMenuForm : Form
    {
        public MainMenuForm()
        {
            InitializeComponent();
            this.Text = "Menu Chính";
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            this.button1.Click += new System.EventHandler(this.button1_Click);
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            Form1 gameForm = new Form1();

            // Ẩn Form Menu
            this.Hide();

            //  Hiển thị Form Game
            gameForm.Show();

            // để hiển thị lại Menu Chính (nếu cần)
            gameForm.FormClosed += GameForm_FormClosed;
        }

        private void GameForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            // Hiển thị lại Menu Chính khi người chơi thoát game
            this.Show();
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnStart_Click_1(object sender, EventArgs e)
        {

        }

        private void btnHighScores_Click(object sender, EventArgs e)
        {
            // Gọi hàm tĩnh HienThiKyLuc từ lớp HighScoreManager
            // Lớp này sẽ tự động tải dữ liệu CSV và hiển thị MessageBox
            HighScoreManager.HienThiKyLuc();
        }
    }
}
