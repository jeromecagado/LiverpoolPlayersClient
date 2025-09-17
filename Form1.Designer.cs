namespace LiverpoolPlayersClient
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
            liverpoolGrid = new DataGridView();
            btnAddPlayer = new Button();
            btnGetPlayers = new Button();
            btnUpdatePlayer = new Button();
            btnDeletePlayer = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtName = new TextBox();
            txtPosition = new TextBox();
            txtNationality = new TextBox();
            label6 = new Label();
            txtId = new TextBox();
            numAge = new NumericUpDown();
            numJersey = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)liverpoolGrid).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numAge).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numJersey).BeginInit();
            SuspendLayout();
            // 
            // liverpoolGrid
            // 
            liverpoolGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            liverpoolGrid.Location = new Point(60, 2);
            liverpoolGrid.Name = "liverpoolGrid";
            liverpoolGrid.RowHeadersWidth = 51;
            liverpoolGrid.Size = new Size(694, 246);
            liverpoolGrid.TabIndex = 0;
            // 
            // btnAddPlayer
            // 
            btnAddPlayer.Location = new Point(548, 326);
            btnAddPlayer.Name = "btnAddPlayer";
            btnAddPlayer.Size = new Size(114, 29);
            btnAddPlayer.TabIndex = 1;
            btnAddPlayer.Text = "Add Player";
            btnAddPlayer.UseVisualStyleBackColor = true;
            btnAddPlayer.Click += btnAddPlayer_Click;
            // 
            // btnGetPlayers
            // 
            btnGetPlayers.Location = new Point(264, 254);
            btnGetPlayers.Name = "btnGetPlayers";
            btnGetPlayers.Size = new Size(114, 29);
            btnGetPlayers.TabIndex = 2;
            btnGetPlayers.Text = "Get Players";
            btnGetPlayers.UseVisualStyleBackColor = true;
            btnGetPlayers.Click += btnGetPlayers_Click;
            // 
            // btnUpdatePlayer
            // 
            btnUpdatePlayer.Location = new Point(548, 391);
            btnUpdatePlayer.Name = "btnUpdatePlayer";
            btnUpdatePlayer.Size = new Size(126, 29);
            btnUpdatePlayer.TabIndex = 3;
            btnUpdatePlayer.Text = "Update Player";
            btnUpdatePlayer.UseVisualStyleBackColor = true;
            btnUpdatePlayer.Click += btnUpdatePlayer_Click;
            // 
            // btnDeletePlayer
            // 
            btnDeletePlayer.Location = new Point(647, 254);
            btnDeletePlayer.Name = "btnDeletePlayer";
            btnDeletePlayer.Size = new Size(94, 29);
            btnDeletePlayer.TabIndex = 4;
            btnDeletePlayer.Text = "Delete Player";
            btnDeletePlayer.UseVisualStyleBackColor = true;
            btnDeletePlayer.Click += btnDeletePlayer_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(69, 362);
            label1.Name = "label1";
            label1.Size = new Size(49, 20);
            label1.TabIndex = 5;
            label1.Text = "Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(57, 399);
            label2.Name = "label2";
            label2.Size = new Size(61, 20);
            label2.TabIndex = 6;
            label2.Text = "Position";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(264, 333);
            label3.Name = "label3";
            label3.Size = new Size(106, 20);
            label3.TabIndex = 7;
            label3.Text = "Jersey Number";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(334, 366);
            label4.Name = "label4";
            label4.Size = new Size(36, 20);
            label4.TabIndex = 8;
            label4.Text = "Age";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(288, 399);
            label5.Name = "label5";
            label5.Size = new Size(82, 20);
            label5.TabIndex = 9;
            label5.Text = "Nationality";
            // 
            // txtName
            // 
            txtName.Location = new Point(127, 356);
            txtName.Name = "txtName";
            txtName.Size = new Size(125, 27);
            txtName.TabIndex = 10;
            // 
            // txtPosition
            // 
            txtPosition.Location = new Point(127, 392);
            txtPosition.Name = "txtPosition";
            txtPosition.Size = new Size(125, 27);
            txtPosition.TabIndex = 11;
            // 
            // txtNationality
            // 
            txtNationality.Location = new Point(376, 392);
            txtNationality.Name = "txtNationality";
            txtNationality.Size = new Size(125, 27);
            txtNationality.TabIndex = 14;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(96, 326);
            label6.Name = "label6";
            label6.Size = new Size(22, 20);
            label6.TabIndex = 15;
            label6.Text = "Id";
            // 
            // txtId
            // 
            txtId.Location = new Point(127, 323);
            txtId.Name = "txtId";
            txtId.Size = new Size(125, 27);
            txtId.TabIndex = 16;
            // 
            // numAge
            // 
            numAge.Location = new Point(376, 360);
            numAge.Maximum = new decimal(new int[] { 60, 0, 0, 0 });
            numAge.Minimum = new decimal(new int[] { 15, 0, 0, 0 });
            numAge.Name = "numAge";
            numAge.Size = new Size(150, 27);
            numAge.TabIndex = 17;
            numAge.Value = new decimal(new int[] { 15, 0, 0, 0 });
            // 
            // numJersey
            // 
            numJersey.Location = new Point(376, 328);
            numJersey.Maximum = new decimal(new int[] { 99, 0, 0, 0 });
            numJersey.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numJersey.Name = "numJersey";
            numJersey.Size = new Size(150, 27);
            numJersey.TabIndex = 18;
            numJersey.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(numJersey);
            Controls.Add(numAge);
            Controls.Add(txtId);
            Controls.Add(label6);
            Controls.Add(txtNationality);
            Controls.Add(txtPosition);
            Controls.Add(txtName);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnDeletePlayer);
            Controls.Add(btnUpdatePlayer);
            Controls.Add(btnGetPlayers);
            Controls.Add(btnAddPlayer);
            Controls.Add(liverpoolGrid);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)liverpoolGrid).EndInit();
            ((System.ComponentModel.ISupportInitialize)numAge).EndInit();
            ((System.ComponentModel.ISupportInitialize)numJersey).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView liverpoolGrid;
        private Button btnAddPlayer;
        private Button btnGetPlayers;
        private Button btnUpdatePlayer;
        private Button btnDeletePlayer;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtName;
        private TextBox txtPosition;
        private TextBox txtNationality;
        private Label label6;
        private TextBox txtId;
        private NumericUpDown numAge;
        private NumericUpDown numJersey;
    }
}
