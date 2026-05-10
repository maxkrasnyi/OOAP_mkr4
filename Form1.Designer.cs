namespace OOAP_mkr4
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
            cmbArtifact1 = new ComboBox();
            cmbArtifact2 = new ComboBox();
            btnAction = new Button();
            lblStatus = new Label();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // cmbArtifact1
            // 
            cmbArtifact1.FormattingEnabled = true;
            cmbArtifact1.Items.AddRange(new object[] { "Сокира", "Накидка", "Амулет", "Посох", "Мотузка", "Крюк", "Пляшка", "Чоботи" });
            cmbArtifact1.Location = new Point(104, 32);
            cmbArtifact1.Name = "cmbArtifact1";
            cmbArtifact1.Size = new Size(151, 28);
            cmbArtifact1.TabIndex = 0;
            // 
            // cmbArtifact2
            // 
            cmbArtifact2.FormattingEnabled = true;
            cmbArtifact2.Items.AddRange(new object[] { "Сокира", "Накидка", "Амулет", "Посох", "Мотузка", "Крюк", "Пляшка", "Чоботи" });
            cmbArtifact2.Location = new Point(491, 32);
            cmbArtifact2.Name = "cmbArtifact2";
            cmbArtifact2.Size = new Size(151, 28);
            cmbArtifact2.TabIndex = 1;
            // 
            // btnAction
            // 
            btnAction.Location = new Point(328, 95);
            btnAction.Name = "btnAction";
            btnAction.Size = new Size(94, 29);
            btnAction.TabIndex = 2;
            btnAction.Text = "Почати гру";
            btnAction.UseVisualStyleBackColor = true;
            btnAction.Click += btnAction_Click;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(12, 150);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(0, 20);
            lblStatus.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(135, 9);
            label1.Name = "label1";
            label1.Size = new Size(85, 20);
            label1.TabIndex = 4;
            label1.Text = "Артефакт 1";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(523, 9);
            label2.Name = "label2";
            label2.Size = new Size(85, 20);
            label2.TabIndex = 5;
            label2.Text = "Артефакт 2";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            ClientSize = new Size(763, 308);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lblStatus);
            Controls.Add(btnAction);
            Controls.Add(cmbArtifact2);
            Controls.Add(cmbArtifact1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbArtifact1;
        private ComboBox cmbArtifact2;
        private Button btnAction;
        private Label lblStatus;
        private Label label1;
        private Label label2;
    }
}
