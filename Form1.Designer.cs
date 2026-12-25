namespace OssetianWordGame
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            labelTitle = new Label();
            listViewTheory = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            buttonStart = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 16F);
            labelTitle.Location = new Point(214, 18);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(394, 30);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "Мини игра по изучению осетинского";
            // 
            // listViewTheory
            // 
            listViewTheory.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2 });
            listViewTheory.Location = new Point(105, 104);
            listViewTheory.Name = "listViewTheory";
            listViewTheory.Size = new Size(673, 250);
            listViewTheory.TabIndex = 1;
            listViewTheory.UseCompatibleStateImageBehavior = false;
            listViewTheory.View = View.Details;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "Русский";
            columnHeader1.Width = 350;
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "Осетинский";
            columnHeader2.Width = 350;
            // 
            // buttonStart
            // 
            buttonStart.BackColor = SystemColors.ActiveCaption;
            buttonStart.Location = new Point(557, 377);
            buttonStart.Name = "buttonStart";
            buttonStart.Size = new Size(221, 50);
            buttonStart.TabIndex = 2;
            buttonStart.Text = "Перейти к игре";
            buttonStart.UseVisualStyleBackColor = false;
            buttonStart.Click += buttonStart_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F);
            label1.Location = new Point(315, 60);
            label1.Name = "label1";
            label1.Size = new Size(214, 21);
            label1.TabIndex = 3;
            label1.Text = "Учи слова и переходи к игре";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(buttonStart);
            Controls.Add(listViewTheory);
            Controls.Add(labelTitle);
            Name = "Form1";
            Text = "Обучение";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelTitle;
        private ListView listViewTheory;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private Button buttonStart;
        private Label label1;
    }
}
