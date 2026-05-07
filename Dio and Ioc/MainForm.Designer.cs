namespace Dio_and_Ioc
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label labelMessage;
        private System.Windows.Forms.TextBox textBoxMessage;
        private System.Windows.Forms.Label labelService;
        private System.Windows.Forms.ComboBox comboBoxService;
        private System.Windows.Forms.Button buttonSend;
        private System.Windows.Forms.Label labelLogs;
        private System.Windows.Forms.RichTextBox richTextBoxLogs;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            labelMessage = new Label();
            textBoxMessage = new TextBox();
            labelService = new Label();
            comboBoxService = new ComboBox();
            buttonSend = new Button();
            labelLogs = new Label();
            richTextBoxLogs = new RichTextBox();
            SuspendLayout();
            // 
            // labelMessage
            // 
            labelMessage.AutoSize = true;
            labelMessage.Location = new Point(21, 25);
            labelMessage.Margin = new Padding(4, 0, 4, 0);
            labelMessage.Name = "labelMessage";
            labelMessage.Size = new Size(112, 25);
            labelMessage.TabIndex = 0;
            labelMessage.Text = "Сообщение:";
            // 
            // textBoxMessage
            // 
            textBoxMessage.Location = new Point(21, 55);
            textBoxMessage.Margin = new Padding(4, 5, 4, 5);
            textBoxMessage.Name = "textBoxMessage";
            textBoxMessage.Size = new Size(770, 31);
            textBoxMessage.TabIndex = 1;
            // 
            // labelService
            // 
            labelService.AutoSize = true;
            labelService.Location = new Point(21, 117);
            labelService.Margin = new Padding(4, 0, 4, 0);
            labelService.Name = "labelService";
            labelService.Size = new Size(159, 25);
            labelService.TabIndex = 2;
            labelService.Text = "Тип уведомления:";
            // 
            // comboBoxService
            // 
            comboBoxService.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxService.Location = new Point(21, 147);
            comboBoxService.Margin = new Padding(4, 5, 4, 5);
            comboBoxService.Name = "comboBoxService";
            comboBoxService.Size = new Size(355, 33);
            comboBoxService.TabIndex = 3;
            // 
            // buttonSend
            // 
            buttonSend.Location = new Point(400, 145);
            buttonSend.Margin = new Padding(4, 5, 4, 5);
            buttonSend.Name = "buttonSend";
            buttonSend.Size = new Size(257, 42);
            buttonSend.TabIndex = 4;
            buttonSend.Text = "Отправить уведомление";
            buttonSend.UseVisualStyleBackColor = true;
            buttonSend.Click += buttonSend_Click;
            // 
            // labelLogs
            // 
            labelLogs.AutoSize = true;
            labelLogs.Location = new Point(21, 217);
            labelLogs.Margin = new Padding(4, 0, 4, 0);
            labelLogs.Name = "labelLogs";
            labelLogs.Size = new Size(56, 25);
            labelLogs.TabIndex = 5;
            labelLogs.Text = "Логи:";
            // 
            // richTextBoxLogs
            // 
            richTextBoxLogs.Font = new Font("Consolas", 9F);
            richTextBoxLogs.Location = new Point(21, 247);
            richTextBoxLogs.Margin = new Padding(4, 5, 4, 5);
            richTextBoxLogs.Name = "richTextBoxLogs";
            richTextBoxLogs.ReadOnly = true;
            richTextBoxLogs.Size = new Size(770, 414);
            richTextBoxLogs.TabIndex = 6;
            richTextBoxLogs.Text = "";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(847, 699);
            Controls.Add(richTextBoxLogs);
            Controls.Add(labelLogs);
            Controls.Add(buttonSend);
            Controls.Add(comboBoxService);
            Controls.Add(labelService);
            Controls.Add(textBoxMessage);
            Controls.Add(labelMessage);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4, 5, 4, 5);
            MaximizeBox = false;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Сервис уведомлений";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
