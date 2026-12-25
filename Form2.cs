using System;
using System.Drawing;
using System.Windows.Forms;

namespace OssetianWordGame
{
    public partial class Form2 : Form
    {
        Bitmap empty_cell, check_cell;

        public Form2()
        {
            InitializeComponent();

            // Добавляем 3 строки
            dataGridViewBoard.Rows.Add(3);
            dataGridViewBoard.AllowUserToAddRows = false;
            dataGridViewBoard.AllowUserToDeleteRows = false;
            dataGridViewBoard.ReadOnly = true;
            dataGridViewBoard.RowHeadersVisible = false;
            dataGridViewBoard.ColumnHeadersVisible = false;
            dataGridViewBoard.ScrollBars = ScrollBars.None;

            for (int i = 0; i < 3; i++)
            {
                dataGridViewBoard.Rows[i].Height = 100;
            }

            // Загружаем картинки
            empty_cell = new Bitmap("images/empty.png");
            check_cell = new Bitmap("images/check.png");

            // Заполняем поле: в первой ячейке галочка, в остальных пустые
            for (int row = 0; row < 3; row++)
            {
                for (int col = 0; col < 3; col++)
                {
                    if (row == 0 && col == 0)
                        dataGridViewBoard.Rows[row].Cells[col].Value = check_cell;
                    else
                        dataGridViewBoard.Rows[row].Cells[col].Value = empty_cell;
                }
            }
        }
    }
}