#nullable disable
namespace CardGame.UI
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            tableMain = new TableLayoutPanel();
            lblStatus = new Label();
            panelOpponent = new Panel();
            lblOpponent = new Label();
            btnAttackHero = new Button();
            flpEnemyBoard = new FlowLayoutPanel();
            btnEnemy1 = new Button();
            btnEnemy2 = new Button();
            btnEnemy3 = new Button();
            btnEnemy4 = new Button();
            btnEnemy5 = new Button();
            btnEnemy6 = new Button();
            flpMyBoard = new FlowLayoutPanel();
            btnMy1 = new Button();
            btnMy2 = new Button();
            btnMy3 = new Button();
            btnMy4 = new Button();
            btnMy5 = new Button();
            btnMy6 = new Button();
            lblCurrent = new Label();
            flpHand = new FlowLayoutPanel();
            btnHand1 = new Button();
            btnHand2 = new Button();
            btnHand3 = new Button();
            btnHand4 = new Button();
            btnHand5 = new Button();
            btnHand6 = new Button();
            btnHand7 = new Button();
            btnHand8 = new Button();
            btnHand9 = new Button();
            btnHand10 = new Button();
            btnHand11 = new Button();
            btnHand12 = new Button();
            flpButtons = new FlowLayoutPanel();
            btnEndTurn = new Button();
            btnNew = new Button();
            btnSave = new Button();
            btnLoad = new Button();
            lstLog = new ListBox();
            tableMain.SuspendLayout();
            panelOpponent.SuspendLayout();
            flpEnemyBoard.SuspendLayout();
            flpMyBoard.SuspendLayout();
            flpHand.SuspendLayout();
            flpButtons.SuspendLayout();
            SuspendLayout();
            // 
            // tableMain
            // 
            tableMain.ColumnCount = 1;
            tableMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableMain.Controls.Add(lblStatus, 0, 0);
            tableMain.Controls.Add(panelOpponent, 0, 1);
            tableMain.Controls.Add(flpEnemyBoard, 0, 2);
            tableMain.Controls.Add(flpMyBoard, 0, 3);
            tableMain.Controls.Add(lblCurrent, 0, 4);
            tableMain.Controls.Add(flpHand, 0, 5);
            tableMain.Controls.Add(flpButtons, 0, 6);
            tableMain.Controls.Add(lstLog, 0, 8);
            tableMain.Dock = DockStyle.Fill;
            tableMain.Location = new Point(0, 0);
            tableMain.Name = "tableMain";
            tableMain.Padding = new Padding(8);
            tableMain.RowCount = 9;
            tableMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            tableMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tableMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 128F));
            tableMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 128F));
            tableMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 140F));
            tableMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tableMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tableMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableMain.Size = new Size(1000, 780);
            tableMain.TabIndex = 0;
            // 
            // lblStatus
            // 
            lblStatus.Dock = DockStyle.Fill;
            lblStatus.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblStatus.Location = new Point(11, 8);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(978, 32);
            lblStatus.TabIndex = 0;
            lblStatus.Text = "Ходит:";
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panelOpponent
            // 
            panelOpponent.Controls.Add(lblOpponent);
            panelOpponent.Controls.Add(btnAttackHero);
            panelOpponent.Dock = DockStyle.Fill;
            panelOpponent.Location = new Point(11, 43);
            panelOpponent.Name = "panelOpponent";
            panelOpponent.Size = new Size(978, 30);
            panelOpponent.TabIndex = 1;
            // 
            // lblOpponent
            // 
            lblOpponent.Dock = DockStyle.Fill;
            lblOpponent.Location = new Point(0, 0);
            lblOpponent.Name = "lblOpponent";
            lblOpponent.Size = new Size(778, 30);
            lblOpponent.TabIndex = 0;
            lblOpponent.Text = "Противник";
            lblOpponent.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnAttackHero
            // 
            btnAttackHero.Dock = DockStyle.Right;
            btnAttackHero.Location = new Point(778, 0);
            btnAttackHero.Name = "btnAttackHero";
            btnAttackHero.Size = new Size(200, 30);
            btnAttackHero.TabIndex = 1;
            btnAttackHero.Text = "Атаковать героя";
            btnAttackHero.UseVisualStyleBackColor = true;
            btnAttackHero.Click += btnAttackHero_Click;
            // 
            // flpEnemyBoard
            // 
            flpEnemyBoard.AutoScroll = true;
            flpEnemyBoard.BorderStyle = BorderStyle.FixedSingle;
            flpEnemyBoard.Controls.Add(btnEnemy1);
            flpEnemyBoard.Controls.Add(btnEnemy2);
            flpEnemyBoard.Controls.Add(btnEnemy3);
            flpEnemyBoard.Controls.Add(btnEnemy4);
            flpEnemyBoard.Controls.Add(btnEnemy5);
            flpEnemyBoard.Controls.Add(btnEnemy6);
            flpEnemyBoard.Dock = DockStyle.Fill;
            flpEnemyBoard.Location = new Point(11, 79);
            flpEnemyBoard.Name = "flpEnemyBoard";
            flpEnemyBoard.Size = new Size(978, 122);
            flpEnemyBoard.TabIndex = 2;
            flpEnemyBoard.WrapContents = false;
            // 
            // btnEnemy1
            // 
            btnEnemy1.BackColor = Color.MistyRose;
            btnEnemy1.Location = new Point(3, 3);
            btnEnemy1.Name = "btnEnemy1";
            btnEnemy1.Size = new Size(150, 100);
            btnEnemy1.TabIndex = 0;
            btnEnemy1.Text = "Существо 1";
            btnEnemy1.UseVisualStyleBackColor = false;
            btnEnemy1.Click += btnEnemy_Click;
            // 
            // btnEnemy2
            // 
            btnEnemy2.BackColor = Color.MistyRose;
            btnEnemy2.Location = new Point(159, 3);
            btnEnemy2.Name = "btnEnemy2";
            btnEnemy2.Size = new Size(150, 100);
            btnEnemy2.TabIndex = 1;
            btnEnemy2.Text = "Существо 2";
            btnEnemy2.UseVisualStyleBackColor = false;
            btnEnemy2.Click += btnEnemy_Click;
            // 
            // btnEnemy3
            // 
            btnEnemy3.BackColor = Color.MistyRose;
            btnEnemy3.Location = new Point(315, 3);
            btnEnemy3.Name = "btnEnemy3";
            btnEnemy3.Size = new Size(150, 100);
            btnEnemy3.TabIndex = 2;
            btnEnemy3.Text = "Существо 3";
            btnEnemy3.UseVisualStyleBackColor = false;
            btnEnemy3.Click += btnEnemy_Click;
            // 
            // btnEnemy4
            // 
            btnEnemy4.BackColor = Color.MistyRose;
            btnEnemy4.Location = new Point(471, 3);
            btnEnemy4.Name = "btnEnemy4";
            btnEnemy4.Size = new Size(150, 100);
            btnEnemy4.TabIndex = 3;
            btnEnemy4.Text = "Существо 4";
            btnEnemy4.UseVisualStyleBackColor = false;
            btnEnemy4.Click += btnEnemy_Click;
            // 
            // btnEnemy5
            // 
            btnEnemy5.BackColor = Color.MistyRose;
            btnEnemy5.Location = new Point(627, 3);
            btnEnemy5.Name = "btnEnemy5";
            btnEnemy5.Size = new Size(150, 100);
            btnEnemy5.TabIndex = 4;
            btnEnemy5.Text = "Существо 5";
            btnEnemy5.UseVisualStyleBackColor = false;
            btnEnemy5.Click += btnEnemy_Click;
            // 
            // btnEnemy6
            // 
            btnEnemy6.BackColor = Color.MistyRose;
            btnEnemy6.Location = new Point(783, 3);
            btnEnemy6.Name = "btnEnemy6";
            btnEnemy6.Size = new Size(150, 100);
            btnEnemy6.TabIndex = 5;
            btnEnemy6.Text = "Существо 6";
            btnEnemy6.UseVisualStyleBackColor = false;
            btnEnemy6.Click += btnEnemy_Click;
            // 
            // flpMyBoard
            // 
            flpMyBoard.AutoScroll = true;
            flpMyBoard.BorderStyle = BorderStyle.FixedSingle;
            flpMyBoard.Controls.Add(btnMy1);
            flpMyBoard.Controls.Add(btnMy2);
            flpMyBoard.Controls.Add(btnMy3);
            flpMyBoard.Controls.Add(btnMy4);
            flpMyBoard.Controls.Add(btnMy5);
            flpMyBoard.Controls.Add(btnMy6);
            flpMyBoard.Dock = DockStyle.Fill;
            flpMyBoard.Location = new Point(11, 207);
            flpMyBoard.Name = "flpMyBoard";
            flpMyBoard.Size = new Size(978, 122);
            flpMyBoard.TabIndex = 3;
            flpMyBoard.WrapContents = false;
            // 
            // btnMy1
            // 
            btnMy1.BackColor = Color.Honeydew;
            btnMy1.Location = new Point(3, 3);
            btnMy1.Name = "btnMy1";
            btnMy1.Size = new Size(150, 100);
            btnMy1.TabIndex = 0;
            btnMy1.Text = "Существо 1";
            btnMy1.UseVisualStyleBackColor = false;
            btnMy1.Click += btnMy_Click;
            // 
            // btnMy2
            // 
            btnMy2.BackColor = Color.Honeydew;
            btnMy2.Location = new Point(159, 3);
            btnMy2.Name = "btnMy2";
            btnMy2.Size = new Size(150, 100);
            btnMy2.TabIndex = 1;
            btnMy2.Text = "Существо 2";
            btnMy2.UseVisualStyleBackColor = false;
            btnMy2.Click += btnMy_Click;
            // 
            // btnMy3
            // 
            btnMy3.BackColor = Color.Honeydew;
            btnMy3.Location = new Point(315, 3);
            btnMy3.Name = "btnMy3";
            btnMy3.Size = new Size(150, 100);
            btnMy3.TabIndex = 2;
            btnMy3.Text = "Существо 3";
            btnMy3.UseVisualStyleBackColor = false;
            btnMy3.Click += btnMy_Click;
            // 
            // btnMy4
            // 
            btnMy4.BackColor = Color.Honeydew;
            btnMy4.Location = new Point(471, 3);
            btnMy4.Name = "btnMy4";
            btnMy4.Size = new Size(150, 100);
            btnMy4.TabIndex = 3;
            btnMy4.Text = "Существо 4";
            btnMy4.UseVisualStyleBackColor = false;
            btnMy4.Click += btnMy_Click;
            // 
            // btnMy5
            // 
            btnMy5.BackColor = Color.Honeydew;
            btnMy5.Location = new Point(627, 3);
            btnMy5.Name = "btnMy5";
            btnMy5.Size = new Size(150, 100);
            btnMy5.TabIndex = 4;
            btnMy5.Text = "Существо 5";
            btnMy5.UseVisualStyleBackColor = false;
            btnMy5.Click += btnMy_Click;
            // 
            // btnMy6
            // 
            btnMy6.BackColor = Color.Honeydew;
            btnMy6.Location = new Point(783, 3);
            btnMy6.Name = "btnMy6";
            btnMy6.Size = new Size(150, 100);
            btnMy6.TabIndex = 5;
            btnMy6.Text = "Существо 6";
            btnMy6.UseVisualStyleBackColor = false;
            btnMy6.Click += btnMy_Click;
            // 
            // lblCurrent
            // 
            lblCurrent.Dock = DockStyle.Fill;
            lblCurrent.Location = new Point(11, 332);
            lblCurrent.Name = "lblCurrent";
            lblCurrent.Size = new Size(978, 30);
            lblCurrent.TabIndex = 4;
            lblCurrent.Text = "Вы";
            lblCurrent.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // flpHand
            // 
            flpHand.AutoScroll = true;
            flpHand.BorderStyle = BorderStyle.FixedSingle;
            flpHand.Controls.Add(btnHand1);
            flpHand.Controls.Add(btnHand2);
            flpHand.Controls.Add(btnHand3);
            flpHand.Controls.Add(btnHand4);
            flpHand.Controls.Add(btnHand5);
            flpHand.Controls.Add(btnHand6);
            flpHand.Controls.Add(btnHand7);
            flpHand.Controls.Add(btnHand8);
            flpHand.Controls.Add(btnHand9);
            flpHand.Controls.Add(btnHand10);
            flpHand.Controls.Add(btnHand11);
            flpHand.Controls.Add(btnHand12);
            flpHand.Dock = DockStyle.Fill;
            flpHand.Location = new Point(11, 365);
            flpHand.Name = "flpHand";
            flpHand.Size = new Size(978, 134);
            flpHand.TabIndex = 5;
            flpHand.WrapContents = false;
            // 
            // btnHand1
            // 
            btnHand1.BackColor = Color.LightYellow;
            btnHand1.Location = new Point(3, 3);
            btnHand1.Name = "btnHand1";
            btnHand1.Size = new Size(150, 110);
            btnHand1.TabIndex = 0;
            btnHand1.Text = "Карта 1";
            btnHand1.UseVisualStyleBackColor = false;
            btnHand1.Click += btnHand_Click;
            // 
            // btnHand2
            // 
            btnHand2.BackColor = Color.LightYellow;
            btnHand2.Location = new Point(159, 3);
            btnHand2.Name = "btnHand2";
            btnHand2.Size = new Size(150, 110);
            btnHand2.TabIndex = 1;
            btnHand2.Text = "Карта 2";
            btnHand2.UseVisualStyleBackColor = false;
            btnHand2.Click += btnHand_Click;
            // 
            // btnHand3
            // 
            btnHand3.BackColor = Color.LightYellow;
            btnHand3.Location = new Point(315, 3);
            btnHand3.Name = "btnHand3";
            btnHand3.Size = new Size(150, 110);
            btnHand3.TabIndex = 2;
            btnHand3.Text = "Карта 3";
            btnHand3.UseVisualStyleBackColor = false;
            btnHand3.Click += btnHand_Click;
            // 
            // btnHand4
            // 
            btnHand4.BackColor = Color.LightYellow;
            btnHand4.Location = new Point(471, 3);
            btnHand4.Name = "btnHand4";
            btnHand4.Size = new Size(150, 110);
            btnHand4.TabIndex = 3;
            btnHand4.Text = "Карта 4";
            btnHand4.UseVisualStyleBackColor = false;
            btnHand4.Click += btnHand_Click;
            // 
            // btnHand5
            // 
            btnHand5.BackColor = Color.LightYellow;
            btnHand5.Location = new Point(627, 3);
            btnHand5.Name = "btnHand5";
            btnHand5.Size = new Size(150, 110);
            btnHand5.TabIndex = 4;
            btnHand5.Text = "Карта 5";
            btnHand5.UseVisualStyleBackColor = false;
            btnHand5.Click += btnHand_Click;
            // 
            // btnHand6
            // 
            btnHand6.BackColor = Color.LightYellow;
            btnHand6.Location = new Point(783, 3);
            btnHand6.Name = "btnHand6";
            btnHand6.Size = new Size(150, 110);
            btnHand6.TabIndex = 5;
            btnHand6.Text = "Карта 6";
            btnHand6.UseVisualStyleBackColor = false;
            btnHand6.Click += btnHand_Click;
            // 
            // btnHand7
            // 
            btnHand7.BackColor = Color.LightYellow;
            btnHand7.Location = new Point(939, 3);
            btnHand7.Name = "btnHand7";
            btnHand7.Size = new Size(150, 110);
            btnHand7.TabIndex = 6;
            btnHand7.Text = "Карта 7";
            btnHand7.UseVisualStyleBackColor = false;
            btnHand7.Click += btnHand_Click;
            // 
            // btnHand8
            // 
            btnHand8.BackColor = Color.LightYellow;
            btnHand8.Location = new Point(1095, 3);
            btnHand8.Name = "btnHand8";
            btnHand8.Size = new Size(150, 110);
            btnHand8.TabIndex = 7;
            btnHand8.Text = "Карта 8";
            btnHand8.UseVisualStyleBackColor = false;
            btnHand8.Click += btnHand_Click;
            // 
            // btnHand9
            // 
            btnHand9.BackColor = Color.LightYellow;
            btnHand9.Location = new Point(1251, 3);
            btnHand9.Name = "btnHand9";
            btnHand9.Size = new Size(150, 110);
            btnHand9.TabIndex = 8;
            btnHand9.Text = "Карта 9";
            btnHand9.UseVisualStyleBackColor = false;
            btnHand9.Click += btnHand_Click;
            // 
            // btnHand10
            // 
            btnHand10.BackColor = Color.LightYellow;
            btnHand10.Location = new Point(1407, 3);
            btnHand10.Name = "btnHand10";
            btnHand10.Size = new Size(150, 110);
            btnHand10.TabIndex = 9;
            btnHand10.Text = "Карта 10";
            btnHand10.UseVisualStyleBackColor = false;
            btnHand10.Click += btnHand_Click;
            // 
            // btnHand11
            // 
            btnHand11.BackColor = Color.LightYellow;
            btnHand11.Location = new Point(1563, 3);
            btnHand11.Name = "btnHand11";
            btnHand11.Size = new Size(150, 110);
            btnHand11.TabIndex = 10;
            btnHand11.Text = "Карта 11";
            btnHand11.UseVisualStyleBackColor = false;
            btnHand11.Click += btnHand_Click;
            // 
            // btnHand12
            // 
            btnHand12.BackColor = Color.LightYellow;
            btnHand12.Location = new Point(1719, 3);
            btnHand12.Name = "btnHand12";
            btnHand12.Size = new Size(150, 110);
            btnHand12.TabIndex = 11;
            btnHand12.Text = "Карта 12";
            btnHand12.UseVisualStyleBackColor = false;
            btnHand12.Click += btnHand_Click;
            // 
            // flpButtons
            // 
            flpButtons.Controls.Add(btnEndTurn);
            flpButtons.Controls.Add(btnNew);
            flpButtons.Controls.Add(btnSave);
            flpButtons.Controls.Add(btnLoad);
            flpButtons.Dock = DockStyle.Fill;
            flpButtons.Location = new Point(11, 505);
            flpButtons.Name = "flpButtons";
            flpButtons.Size = new Size(978, 38);
            flpButtons.TabIndex = 6;
            // 
            // btnEndTurn
            // 
            btnEndTurn.Location = new Point(3, 3);
            btnEndTurn.Name = "btnEndTurn";
            btnEndTurn.Size = new Size(150, 34);
            btnEndTurn.TabIndex = 0;
            btnEndTurn.Text = "Завершить ход";
            btnEndTurn.UseVisualStyleBackColor = true;
            btnEndTurn.Click += btnEndTurn_Click;
            // 
            // btnNew
            // 
            btnNew.Location = new Point(159, 3);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(130, 34);
            btnNew.TabIndex = 1;
            btnNew.Text = "Новая партия";
            btnNew.UseVisualStyleBackColor = true;
            btnNew.Click += btnNew_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(295, 3);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(130, 34);
            btnSave.TabIndex = 2;
            btnSave.Text = "Сохранить...";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(431, 3);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(130, 34);
            btnLoad.TabIndex = 3;
            btnLoad.Text = "Загрузить...";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            // 
            // lstLog
            // 
            lstLog.Dock = DockStyle.Fill;
            lstLog.FormattingEnabled = true;
            lstLog.HorizontalScrollbar = true;
            lstLog.IntegralHeight = false;
            lstLog.ItemHeight = 15;
            lstLog.Location = new Point(11, 593);
            lstLog.Name = "lstLog";
            lstLog.Size = new Size(978, 176);
            lstLog.TabIndex = 8;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 780);
            Controls.Add(tableMain);
            MinimumSize = new Size(1000, 700);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Карточная игра";
            Load += MainForm_Load;
            tableMain.ResumeLayout(false);
            panelOpponent.ResumeLayout(false);
            flpEnemyBoard.ResumeLayout(false);
            flpMyBoard.ResumeLayout(false);
            flpHand.ResumeLayout(false);
            flpButtons.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableMain;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Panel panelOpponent;
        private System.Windows.Forms.Label lblOpponent;
        private System.Windows.Forms.Button btnAttackHero;
        private System.Windows.Forms.FlowLayoutPanel flpEnemyBoard;
        private System.Windows.Forms.FlowLayoutPanel flpMyBoard;
        private System.Windows.Forms.Label lblCurrent;
        private System.Windows.Forms.FlowLayoutPanel flpHand;
        private System.Windows.Forms.FlowLayoutPanel flpButtons;
        private System.Windows.Forms.Button btnEndTurn;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.ListBox lstLog;
        private System.Windows.Forms.Button btnHand1;
        private System.Windows.Forms.Button btnHand2;
        private System.Windows.Forms.Button btnHand3;
        private System.Windows.Forms.Button btnHand4;
        private System.Windows.Forms.Button btnHand5;
        private System.Windows.Forms.Button btnHand6;
        private System.Windows.Forms.Button btnHand7;
        private System.Windows.Forms.Button btnHand8;
        private System.Windows.Forms.Button btnHand9;
        private System.Windows.Forms.Button btnHand10;
        private System.Windows.Forms.Button btnHand11;
        private System.Windows.Forms.Button btnHand12;
        private System.Windows.Forms.Button btnMy1;
        private System.Windows.Forms.Button btnMy2;
        private System.Windows.Forms.Button btnMy3;
        private System.Windows.Forms.Button btnMy4;
        private System.Windows.Forms.Button btnMy5;
        private System.Windows.Forms.Button btnMy6;
        private System.Windows.Forms.Button btnEnemy1;
        private System.Windows.Forms.Button btnEnemy2;
        private System.Windows.Forms.Button btnEnemy3;
        private System.Windows.Forms.Button btnEnemy4;
        private System.Windows.Forms.Button btnEnemy5;
        private System.Windows.Forms.Button btnEnemy6;
    }
}
