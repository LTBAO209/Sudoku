using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sudoku;
namespace Sudoku
{
    
    public static class SudokuGenerator
    {
        private static Random random = new Random();
        // Hàm chính để tạo ra một ma trận Sudoku đã điền đầy đủ
        private static int[,] GenerateFullBoard()
        {
            int[,] board = new int[9, 9];
            Solve(board, 0, 0); // Giải từ ô (0, 0)
            return board;
        }
        private static bool Solve(int[,] board, int row, int col)
        {
            //điều kiện dừng: đã duyệt hết bảng
            if (row == 9) return true;

            //chuyển sang hàng cột tiếp theo
            int nextRow = (col == 8) ? row + 1 : row;
            int nextCol = (col == 8) ? 0 : col + 1;

            //ô đã có số(dùng khi giải 1 bảng có sẵn):bỏ qua
            if (board[row,col]!=0) return Solve(board, nextRow, nextCol);

            //thử các số từ 1-9
            int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
            Shuffle(numbers);  
            foreach (int num in numbers)
            {
                if (IsSafe(board, row, col, num))
                {
                    board[row,col] = num;
                    if(Solve(board,nextRow,nextCol)) return true;
                    board[row, col] = 0;
                }
            }
            return false;
        }

        //ktra đặt num 
        public static bool IsSafe(int[,] board, int row, int col, int num)
        {
            //ktra hàng và cột
            for(int i = 0; i < 9; i++)
            {
                if(board[row,i] == num || board[i,col]==num) return false;
            }

            //ktra ô 3x3
            int startRow = row - row % 3;
            int startCol = col - col % 3;
            for(int i = 0; i < 3; i++)
            {
                for(int j = 0; j < 3; j++)
                {
                    //ktra ô tại vị trí (startRow + 1,startCol + 1)
                    if (board[startRow + i, startCol + j] == num) return false;
                }
            }
            return true;
        }

        //hàm xáo mảng
        private static void Shuffle(int[] a)
        {
            int n = a.Length;
            for(int i = 0;i < n;i++)
            {   
                //chọn vị trí ngẫu nhiên
                int j = random.Next(i,n); //random.Next(min, max)

                int tmp = a[i];
                a[i] = a[j];
                a[j]= tmp;
            }
        }

        //hàm tạo bảng cho người chơi
        public static int[,] Generate(int difficulty, out int[,] solvedBoard)
        {
            int[,] fullBoard = GenerateFullBoard();
            // GÁN LỜI GIẢI ĐÚNG CHO THAM SỐ OUT
            solvedBoard = fullBoard;
            //tạo 1 bản sao để xoá các số
            int[,] puzzle = (int[,])fullBoard.Clone();
            int cellsToRemove = difficulty;
            while (cellsToRemove > 0)
            {
                int row = random.Next(9);
                int col = random.Next(9);

                if (puzzle[row, col] != 0)
                {
                    puzzle[row, col] = 0;
                    cellsToRemove--;
                }
            }
            return puzzle;
        }
    }
}
