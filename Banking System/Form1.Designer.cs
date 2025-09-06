namespace Banking_System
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
            txtBoxOwner = new TextBox();
            label2 = new Label();
            label1 = new Label();
            tableLayoutPanel2 = new TableLayoutPanel();
            welcomelbl = new Label();
            btnCreateOwner = new Button();
            Amount = new NumericUpDown();
            bankOwnerInfo = new DataGridView();
            btnDeposit = new Button();
            btnWithdraw = new Button();
            tableLayoutPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Amount).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bankOwnerInfo).BeginInit();
            SuspendLayout();
            // 
            // txtBoxOwner
            // 
            txtBoxOwner.Font = new Font("Segoe UI Emoji", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtBoxOwner.Location = new Point(98, 65);
            txtBoxOwner.Name = "txtBoxOwner";
            txtBoxOwner.Size = new Size(190, 29);
            txtBoxOwner.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Emoji", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(14, 279);
            label2.Name = "label2";
            label2.Size = new Size(69, 21);
            label2.TabIndex = 1;
            label2.Text = "Amount:";
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Emoji", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(14, 72);
            label1.Name = "label1";
            label1.Size = new Size(60, 21);
            label1.TabIndex = 0;
            label1.Text = "Owner:";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 1;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Controls.Add(welcomelbl, 0, 0);
            tableLayoutPanel2.Location = new Point(2, 2);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 1;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Size = new Size(712, 57);
            tableLayoutPanel2.TabIndex = 6;
            tableLayoutPanel2.Paint += tableLayoutPanel2_Paint;
            // 
            // welcomelbl
            // 
            welcomelbl.AutoSize = true;
            welcomelbl.Dock = DockStyle.Fill;
            welcomelbl.Font = new Font("Segoe UI Emoji", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            welcomelbl.ForeColor = SystemColors.ControlText;
            welcomelbl.Location = new Point(3, 0);
            welcomelbl.Name = "welcomelbl";
            welcomelbl.Size = new Size(706, 57);
            welcomelbl.TabIndex = 0;
            welcomelbl.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnCreateOwner
            // 
            btnCreateOwner.BackColor = SystemColors.Highlight;
            btnCreateOwner.FlatStyle = FlatStyle.Flat;
            btnCreateOwner.Font = new Font("Segoe UI Emoji", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCreateOwner.ForeColor = SystemColors.ControlLightLight;
            btnCreateOwner.Location = new Point(98, 100);
            btnCreateOwner.Name = "btnCreateOwner";
            btnCreateOwner.Size = new Size(190, 32);
            btnCreateOwner.TabIndex = 7;
            btnCreateOwner.Text = "Create Owner";
            btnCreateOwner.UseCompatibleTextRendering = true;
            btnCreateOwner.UseVisualStyleBackColor = false;
            btnCreateOwner.Click += btnCreateOwner_Click;
            // 
            // Amount
            // 
            Amount.Font = new Font("Segoe UI Emoji", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Amount.Location = new Point(98, 271);
            Amount.Maximum = new decimal(new int[] { 999999999, 0, 0, 0 });
            Amount.Name = "Amount";
            Amount.Size = new Size(190, 29);
            Amount.TabIndex = 9;
            // 
            // bankOwnerInfo
            // 
            bankOwnerInfo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            bankOwnerInfo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            bankOwnerInfo.Location = new Point(304, 65);
            bankOwnerInfo.Name = "bankOwnerInfo";
            bankOwnerInfo.Size = new Size(395, 200);
            bankOwnerInfo.TabIndex = 10;
            // 
            // btnDeposit
            // 
            btnDeposit.BackColor = Color.DodgerBlue;
            btnDeposit.FlatStyle = FlatStyle.Flat;
            btnDeposit.Font = new Font("Segoe UI Emoji", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDeposit.ForeColor = SystemColors.ButtonFace;
            btnDeposit.Location = new Point(303, 271);
            btnDeposit.Name = "btnDeposit";
            btnDeposit.Size = new Size(196, 29);
            btnDeposit.TabIndex = 11;
            btnDeposit.Text = "Deposit";
            btnDeposit.UseVisualStyleBackColor = false;
            btnDeposit.Click += btnDeposit_Click;
            // 
            // btnWithdraw
            // 
            btnWithdraw.BackColor = SystemColors.AppWorkspace;
            btnWithdraw.BackgroundImageLayout = ImageLayout.None;
            btnWithdraw.FlatStyle = FlatStyle.Flat;
            btnWithdraw.Font = new Font("Segoe UI Emoji", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnWithdraw.ForeColor = SystemColors.ControlText;
            btnWithdraw.Location = new Point(505, 271);
            btnWithdraw.Name = "btnWithdraw";
            btnWithdraw.Size = new Size(193, 29);
            btnWithdraw.TabIndex = 12;
            btnWithdraw.Text = "Withdraw";
            btnWithdraw.UseVisualStyleBackColor = false;
            btnWithdraw.Click += btnWithdraw_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(714, 312);
            Controls.Add(btnWithdraw);
            Controls.Add(btnDeposit);
            Controls.Add(bankOwnerInfo);
            Controls.Add(Amount);
            Controls.Add(label2);
            Controls.Add(txtBoxOwner);
            Controls.Add(label1);
            Controls.Add(btnCreateOwner);
            Controls.Add(tableLayoutPanel2);
            Name = "Form1";
            Text = "Form1";
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)Amount).EndInit();
            ((System.ComponentModel.ISupportInitialize)bankOwnerInfo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox txtBoxOwner;
        private Label label1;
        private Label label2;
        private TableLayoutPanel tableLayoutPanel2;
        private Label welcomelbl;
        private Button btnCreateOwner;
        private NumericUpDown Amount;
        private DataGridView bankOwnerInfo;
        private Button btnDeposit;
        private Button btnWithdraw;
    }
}
