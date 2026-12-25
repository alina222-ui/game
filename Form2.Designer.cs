namespace OssetianWordGame
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dataGridViewBoard = new DataGridView();
            Column1 = new DataGridViewImageColumn();
            Column2 = new DataGridViewImageColumn();
            Column3 = new DataGridViewImageColumn();
            ((System.ComponentModel.ISupportInitialize)dataGridViewBoard).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewBoard
            // 
            dataGridViewBoard.AllowUserToAddRows = false;
            dataGridViewBoard.AllowUserToDeleteRows = false;
            dataGridViewBoard.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewBoard.ColumnHeadersVisible = false;
            dataGridViewBoard.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3 });
            dataGridViewBoard.Location = new Point(80, 59);
            dataGridViewBoard.Name = "dataGridViewBoard";
            dataGridViewBoard.RowHeadersVisible = false;
            dataGridViewBoard.Size = new Size(366, 295);
            dataGridViewBoard.TabIndex = 0;
            // 
            // Column1
            // 
            Column1.HeaderText = "Column1";
            Column1.Name = "Column1";
            // 
            // Column2
            // 
            Column2.HeaderText = "Column2";
            Column2.Name = "Column2";
            // 
            // Column3
            // 
            Column3.HeaderText = "Column3";
            Column3.Name = "Column3";
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridViewBoard);
            Name = "Form2";
            Text = "Form2";
            ((System.ComponentModel.ISupportInitialize)dataGridViewBoard).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridViewBoard;
        private DataGridViewImageColumn Column1;
        private DataGridViewImageColumn Column2;
        private DataGridViewImageColumn Column3;
    }
}