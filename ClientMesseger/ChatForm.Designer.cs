namespace ClientMesseger
{
    partial class ChatForm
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
            components = new System.ComponentModel.Container();
            listBox1 = new ListBox();
            textBoxSendMess = new TextBox();
            buttonSend = new Button();
            contextMenuStrip1 = new ContextMenuStrip(components);
            buttonBack = new Button();
            comboBox1 = new ComboBox();
            SuspendLayout();
            // 
            // listBox1
            // 
            listBox1.Font = new Font("Sitka Small", 11.7818184F, FontStyle.Bold, GraphicsUnit.Point, 204);
            listBox1.FormattingEnabled = true;
            listBox1.Items.AddRange(new object[] { "" });
            listBox1.Location = new Point(109, 120);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(279, 186);
            listBox1.TabIndex = 0;
            // 
            // textBoxSendMess
            // 
            textBoxSendMess.Font = new Font("Sitka Small", 11.7818184F, FontStyle.Bold, GraphicsUnit.Point, 204);
            textBoxSendMess.Location = new Point(488, 205);
            textBoxSendMess.Name = "textBoxSendMess";
            textBoxSendMess.Size = new Size(231, 30);
            textBoxSendMess.TabIndex = 1;
            // 
            // buttonSend
            // 
            buttonSend.BackColor = Color.DarkSeaGreen;
            buttonSend.Font = new Font("Sitka Small", 11.7818184F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonSend.Location = new Point(527, 264);
            buttonSend.Name = "buttonSend";
            buttonSend.Size = new Size(155, 42);
            buttonSend.TabIndex = 2;
            buttonSend.Text = "Send";
            buttonSend.UseVisualStyleBackColor = false;
            buttonSend.Click += buttonSend_Click;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(18, 18);
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // buttonBack
            // 
            buttonBack.BackColor = Color.IndianRed;
            buttonBack.Font = new Font("Sitka Small", 11.7818184F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonBack.Location = new Point(12, 22);
            buttonBack.Name = "buttonBack";
            buttonBack.Size = new Size(155, 42);
            buttonBack.TabIndex = 4;
            buttonBack.Text = "Back";
            buttonBack.UseVisualStyleBackColor = false;
            buttonBack.Click += buttonBack_Click;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(527, 135);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(139, 27);
            comboBox1.TabIndex = 5;
            // 
            // ChatForm
            // 
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 224, 192);
            ClientSize = new Size(800, 450);
            Controls.Add(comboBox1);
            Controls.Add(buttonBack);
            Controls.Add(buttonSend);
            Controls.Add(textBoxSendMess);
            Controls.Add(listBox1);
            Name = "ChatForm";
            Text = "ChatForm";
            Load += ChatForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox listBox1;
        private TextBox textBoxSendMess;
        private Button buttonSend;
        private ContextMenuStrip contextMenuStrip1;
        private Button buttonBack;
        private ComboBox comboBox1;
    }
}