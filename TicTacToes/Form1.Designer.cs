namespace TicTacToes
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            Row1column1 = new Label();
            Row1column2 = new Label();
            Row1column3 = new Label();
            Row2column3 = new Label();
            Row2column2 = new Label();
            Row2column1 = new Label();
            Row3column3 = new Label();
            Row3column2 = new Label();
            Row3column1 = new Label();
            SaveButton = new Button();
            NewgameButton = new Button();
            ExitButton = new Button();
            WinnerLabel = new Label();
            X_Pic = new PictureBox();
            O_Pic = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)X_Pic).BeginInit();
            ((System.ComponentModel.ISupportInitialize)O_Pic).BeginInit();
            SuspendLayout();
            // 
            // Row1column1
            // 
            Row1column1.BackColor = SystemColors.AppWorkspace;
            Row1column1.BorderStyle = BorderStyle.Fixed3D;
            Row1column1.Location = new Point(12, 22);
            Row1column1.Name = "Row1column1";
            Row1column1.Size = new Size(70, 30);
            Row1column1.TabIndex = 0;
            Row1column1.Click += Row1column1_Click;
            // 
            // Row1column2
            // 
            Row1column2.BackColor = SystemColors.AppWorkspace;
            Row1column2.BorderStyle = BorderStyle.Fixed3D;
            Row1column2.Location = new Point(12, 66);
            Row1column2.Name = "Row1column2";
            Row1column2.Size = new Size(70, 30);
            Row1column2.TabIndex = 1;
            Row1column2.Click += Row1column2_Click;
            // 
            // Row1column3
            // 
            Row1column3.BackColor = SystemColors.AppWorkspace;
            Row1column3.BorderStyle = BorderStyle.Fixed3D;
            Row1column3.Location = new Point(12, 107);
            Row1column3.Name = "Row1column3";
            Row1column3.Size = new Size(70, 30);
            Row1column3.TabIndex = 2;
            Row1column3.Click += Row1column3_Click;
            // 
            // Row2column3
            // 
            Row2column3.BackColor = SystemColors.AppWorkspace;
            Row2column3.BorderStyle = BorderStyle.Fixed3D;
            Row2column3.Location = new Point(101, 107);
            Row2column3.Name = "Row2column3";
            Row2column3.Size = new Size(70, 30);
            Row2column3.TabIndex = 5;
            Row2column3.Click += Row2column3_Click;
            // 
            // Row2column2
            // 
            Row2column2.BackColor = SystemColors.AppWorkspace;
            Row2column2.BorderStyle = BorderStyle.Fixed3D;
            Row2column2.Location = new Point(101, 66);
            Row2column2.Name = "Row2column2";
            Row2column2.Size = new Size(70, 30);
            Row2column2.TabIndex = 4;
            Row2column2.Click += Row2column2_Click;
            // 
            // Row2column1
            // 
            Row2column1.BackColor = SystemColors.AppWorkspace;
            Row2column1.BorderStyle = BorderStyle.Fixed3D;
            Row2column1.Location = new Point(101, 22);
            Row2column1.Name = "Row2column1";
            Row2column1.Size = new Size(70, 30);
            Row2column1.TabIndex = 3;
            Row2column1.Click += Row2column1_Click;
            // 
            // Row3column3
            // 
            Row3column3.BackColor = SystemColors.AppWorkspace;
            Row3column3.BorderStyle = BorderStyle.Fixed3D;
            Row3column3.Location = new Point(188, 107);
            Row3column3.Name = "Row3column3";
            Row3column3.Size = new Size(70, 30);
            Row3column3.TabIndex = 8;
            Row3column3.Click += Row3column3_Click;
            // 
            // Row3column2
            // 
            Row3column2.BackColor = SystemColors.AppWorkspace;
            Row3column2.BorderStyle = BorderStyle.Fixed3D;
            Row3column2.Location = new Point(188, 66);
            Row3column2.Name = "Row3column2";
            Row3column2.Size = new Size(70, 30);
            Row3column2.TabIndex = 7;
            Row3column2.Click += Row3column2_Click;
            // 
            // Row3column1
            // 
            Row3column1.BackColor = SystemColors.AppWorkspace;
            Row3column1.BorderStyle = BorderStyle.Fixed3D;
            Row3column1.Location = new Point(188, 22);
            Row3column1.Name = "Row3column1";
            Row3column1.Size = new Size(70, 30);
            Row3column1.TabIndex = 6;
            Row3column1.Click += Row3column1_Click;
            // 
            // SaveButton
            // 
            SaveButton.Location = new Point(364, 127);
            SaveButton.Name = "SaveButton";
            SaveButton.Size = new Size(94, 29);
            SaveButton.TabIndex = 9;
            SaveButton.Text = "Save Game";
            SaveButton.UseVisualStyleBackColor = true;
            SaveButton.Click += SaveButton_Click;
            // 
            // NewgameButton
            // 
            NewgameButton.Location = new Point(364, 162);
            NewgameButton.Name = "NewgameButton";
            NewgameButton.Size = new Size(94, 29);
            NewgameButton.TabIndex = 10;
            NewgameButton.Text = "New Game";
            NewgameButton.UseVisualStyleBackColor = true;
            NewgameButton.Click += NewgameButton_Click;
            // 
            // ExitButton
            // 
            ExitButton.Location = new Point(364, 197);
            ExitButton.Name = "ExitButton";
            ExitButton.Size = new Size(94, 29);
            ExitButton.TabIndex = 11;
            ExitButton.Text = "Exit";
            ExitButton.UseVisualStyleBackColor = true;
            ExitButton.Click += ExitButton_Click;
            // 
            // WinnerLabel
            // 
            WinnerLabel.BorderStyle = BorderStyle.FixedSingle;
            WinnerLabel.Location = new Point(51, 187);
            WinnerLabel.Name = "WinnerLabel";
            WinnerLabel.Size = new Size(159, 24);
            WinnerLabel.TabIndex = 13;
            // 
            // X_Pic
            // 
            X_Pic.Image = TicTacToes.Properties.Resources.x;
            X_Pic.Location = new Point(364, 23);
            X_Pic.Name = "X_Pic";
            X_Pic.Size = new Size(83, 73);
            X_Pic.SizeMode = PictureBoxSizeMode.StretchImage;
            X_Pic.TabIndex = 14;
            X_Pic.TabStop = false;
            // 
            // O_Pic
            // 
            O_Pic.Image = (Image)resources.GetObject("O_Pic.Image");
            O_Pic.Location = new Point(364, 23);
            O_Pic.Name = "O_Pic";
            O_Pic.Size = new Size(83, 73);
            O_Pic.SizeMode = PictureBoxSizeMode.Zoom;
            O_Pic.TabIndex = 15;
            O_Pic.TabStop = false;
            O_Pic.Visible = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(519, 316);
            Controls.Add(O_Pic);
            Controls.Add(X_Pic);
            Controls.Add(WinnerLabel);
            Controls.Add(ExitButton);
            Controls.Add(NewgameButton);
            Controls.Add(SaveButton);
            Controls.Add(Row3column3);
            Controls.Add(Row3column2);
            Controls.Add(Row3column1);
            Controls.Add(Row2column3);
            Controls.Add(Row2column2);
            Controls.Add(Row2column1);
            Controls.Add(Row1column3);
            Controls.Add(Row1column2);
            Controls.Add(Row1column1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)X_Pic).EndInit();
            ((System.ComponentModel.ISupportInitialize)O_Pic).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label Row1column1;
        private Label Row1column2;
        private Label Row1column3;
        private Label Row2column3;
        private Label Row2column2;
        private Label Row2column1;
        private Label Row3column3;
        private Label Row3column2;
        private Label Row3column1;
        private Button SaveButton;
        private Button NewgameButton;
        private Button ExitButton;
        private Label WinnerLabel;
        private PictureBox X_Pic;
        private PictureBox O_Pic;
    }
}
