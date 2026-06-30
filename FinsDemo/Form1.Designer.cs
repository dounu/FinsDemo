
namespace FinsDemo
{
    partial class Form1
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.ipTextBox = new System.Windows.Forms.TextBox();
            this.portTextBox = new System.Windows.Forms.TextBox();
            this.OmronDataTypeComboBox = new System.Windows.Forms.ComboBox();
            this.ConnectButton = new System.Windows.Forms.Button();
            this.DisconnectButton = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.ReadButton = new System.Windows.Forms.Button();
            this.DataTypeComboBox1 = new System.Windows.Forms.ComboBox();
            this.RCountTextBox = new System.Windows.Forms.TextBox();
            this.RAddressTextBox = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.WritedStateLabel = new System.Windows.Forms.Label();
            this.WriteButton = new System.Windows.Forms.Button();
            this.DataTypeComboBox2 = new System.Windows.Forms.ComboBox();
            this.WValueTextBox = new System.Windows.Forms.TextBox();
            this.WAddressTextBox = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.ConnectState = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // listBox1
            // 
            this.listBox1.FormattingEnabled = true;
            this.listBox1.ItemHeight = 12;
            this.listBox1.Location = new System.Drawing.Point(6, 76);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(295, 172);
            this.listBox1.TabIndex = 0;
            // 
            // ipTextBox
            // 
            this.ipTextBox.Location = new System.Drawing.Point(98, 31);
            this.ipTextBox.Name = "ipTextBox";
            this.ipTextBox.Size = new System.Drawing.Size(134, 21);
            this.ipTextBox.TabIndex = 1;
            this.ipTextBox.Text = "192.168.0.0";
            // 
            // portTextBox
            // 
            this.portTextBox.Location = new System.Drawing.Point(295, 31);
            this.portTextBox.Name = "portTextBox";
            this.portTextBox.Size = new System.Drawing.Size(63, 21);
            this.portTextBox.TabIndex = 2;
            this.portTextBox.Text = "9600";
            // 
            // OmronDataTypeComboBox
            // 
            this.OmronDataTypeComboBox.FormattingEnabled = true;
            this.OmronDataTypeComboBox.Items.AddRange(new object[] {
            "ABCD",
            "BADC",
            "CDAB",
            "DCBA"});
            this.OmronDataTypeComboBox.Location = new System.Drawing.Point(421, 31);
            this.OmronDataTypeComboBox.Name = "OmronDataTypeComboBox";
            this.OmronDataTypeComboBox.Size = new System.Drawing.Size(57, 20);
            this.OmronDataTypeComboBox.TabIndex = 3;
            // 
            // ConnectButton
            // 
            this.ConnectButton.Location = new System.Drawing.Point(541, 31);
            this.ConnectButton.Name = "ConnectButton";
            this.ConnectButton.Size = new System.Drawing.Size(78, 22);
            this.ConnectButton.TabIndex = 4;
            this.ConnectButton.Text = "Connect";
            this.ConnectButton.UseVisualStyleBackColor = true;
            this.ConnectButton.Click += new System.EventHandler(this.ConnectButton_Click);
            // 
            // DisconnectButton
            // 
            this.DisconnectButton.Enabled = false;
            this.DisconnectButton.Location = new System.Drawing.Point(625, 31);
            this.DisconnectButton.Name = "DisconnectButton";
            this.DisconnectButton.Size = new System.Drawing.Size(78, 22);
            this.DisconnectButton.TabIndex = 5;
            this.DisconnectButton.Text = "Disconnect";
            this.DisconnectButton.UseVisualStyleBackColor = true;
            this.DisconnectButton.Click += new System.EventHandler(this.DisconnectButton_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(69, 36);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(23, 12);
            this.label1.TabIndex = 6;
            this.label1.Text = "IP:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(254, 36);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(35, 12);
            this.label2.TabIndex = 7;
            this.label2.Text = "Port:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 41);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(71, 12);
            this.label3.TabIndex = 8;
            this.label3.Text = "DM Address:";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.ReadButton);
            this.groupBox1.Controls.Add(this.DataTypeComboBox1);
            this.groupBox1.Controls.Add(this.RCountTextBox);
            this.groupBox1.Controls.Add(this.RAddressTextBox);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.listBox1);
            this.groupBox1.Location = new System.Drawing.Point(71, 80);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(307, 254);
            this.groupBox1.TabIndex = 9;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "ReadBox";
            // 
            // ReadButton
            // 
            this.ReadButton.Enabled = false;
            this.ReadButton.Location = new System.Drawing.Point(253, 38);
            this.ReadButton.Name = "ReadButton";
            this.ReadButton.Size = new System.Drawing.Size(48, 21);
            this.ReadButton.TabIndex = 12;
            this.ReadButton.Text = "Read";
            this.ReadButton.UseVisualStyleBackColor = true;
            this.ReadButton.Click += new System.EventHandler(this.ReadButton_Click);
            // 
            // DataTypeComboBox1
            // 
            this.DataTypeComboBox1.Enabled = false;
            this.DataTypeComboBox1.FormattingEnabled = true;
            this.DataTypeComboBox1.Items.AddRange(new object[] {
            "Short",
            "Ushort",
            "Int",
            "Uint",
            "Float",
            "Double",
            "String"});
            this.DataTypeComboBox1.Location = new System.Drawing.Point(187, 38);
            this.DataTypeComboBox1.Name = "DataTypeComboBox1";
            this.DataTypeComboBox1.Size = new System.Drawing.Size(60, 20);
            this.DataTypeComboBox1.TabIndex = 11;
            // 
            // RCountTextBox
            // 
            this.RCountTextBox.Enabled = false;
            this.RCountTextBox.Location = new System.Drawing.Point(146, 38);
            this.RCountTextBox.Name = "RCountTextBox";
            this.RCountTextBox.Size = new System.Drawing.Size(35, 21);
            this.RCountTextBox.TabIndex = 10;
            this.RCountTextBox.Text = "1";
            // 
            // RAddressTextBox
            // 
            this.RAddressTextBox.Enabled = false;
            this.RAddressTextBox.Location = new System.Drawing.Point(75, 38);
            this.RAddressTextBox.Name = "RAddressTextBox";
            this.RAddressTextBox.Size = new System.Drawing.Size(65, 21);
            this.RAddressTextBox.TabIndex = 9;
            this.RAddressTextBox.Text = "100";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.WritedStateLabel);
            this.groupBox2.Controls.Add(this.WriteButton);
            this.groupBox2.Controls.Add(this.DataTypeComboBox2);
            this.groupBox2.Controls.Add(this.WValueTextBox);
            this.groupBox2.Controls.Add(this.WAddressTextBox);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Location = new System.Drawing.Point(467, 80);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(307, 254);
            this.groupBox2.TabIndex = 9;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "WriteBox";
            // 
            // WritedStateLabel
            // 
            this.WritedStateLabel.AutoSize = true;
            this.WritedStateLabel.Location = new System.Drawing.Point(185, 70);
            this.WritedStateLabel.Name = "WritedStateLabel";
            this.WritedStateLabel.Size = new System.Drawing.Size(0, 12);
            this.WritedStateLabel.TabIndex = 13;
            // 
            // WriteButton
            // 
            this.WriteButton.Enabled = false;
            this.WriteButton.Location = new System.Drawing.Point(253, 38);
            this.WriteButton.Name = "WriteButton";
            this.WriteButton.Size = new System.Drawing.Size(48, 21);
            this.WriteButton.TabIndex = 12;
            this.WriteButton.Text = "Write";
            this.WriteButton.UseVisualStyleBackColor = true;
            this.WriteButton.Click += new System.EventHandler(this.WriteButton_Click);
            // 
            // DataTypeComboBox2
            // 
            this.DataTypeComboBox2.Enabled = false;
            this.DataTypeComboBox2.FormattingEnabled = true;
            this.DataTypeComboBox2.Items.AddRange(new object[] {
            "Short",
            "Ushort",
            "Int",
            "Uint",
            "Float",
            "Double",
            "String"});
            this.DataTypeComboBox2.Location = new System.Drawing.Point(187, 38);
            this.DataTypeComboBox2.Name = "DataTypeComboBox2";
            this.DataTypeComboBox2.Size = new System.Drawing.Size(60, 20);
            this.DataTypeComboBox2.TabIndex = 11;
            // 
            // WValueTextBox
            // 
            this.WValueTextBox.Enabled = false;
            this.WValueTextBox.Location = new System.Drawing.Point(74, 70);
            this.WValueTextBox.Name = "WValueTextBox";
            this.WValueTextBox.Size = new System.Drawing.Size(87, 21);
            this.WValueTextBox.TabIndex = 10;
            // 
            // WAddressTextBox
            // 
            this.WAddressTextBox.Enabled = false;
            this.WAddressTextBox.Location = new System.Drawing.Point(74, 38);
            this.WAddressTextBox.Name = "WAddressTextBox";
            this.WAddressTextBox.Size = new System.Drawing.Size(87, 21);
            this.WAddressTextBox.TabIndex = 9;
            this.WAddressTextBox.Text = "100";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(6, 79);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(41, 12);
            this.label5.TabIndex = 8;
            this.label5.Text = "Value:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.SystemColors.Control;
            this.label4.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label4.Location = new System.Drawing.Point(6, 41);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(71, 12);
            this.label4.TabIndex = 8;
            this.label4.Text = "DM Address:";
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "TCP",
            "UDP"});
            this.comboBox1.Location = new System.Drawing.Point(6, 31);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(57, 20);
            this.comboBox1.TabIndex = 3;
            this.comboBox1.Tag = "";
            // 
            // ConnectState
            // 
            this.ConnectState.Location = new System.Drawing.Point(721, 33);
            this.ConnectState.Name = "ConnectState";
            this.ConnectState.Size = new System.Drawing.Size(20, 19);
            this.ConnectState.TabIndex = 10;
            this.ConnectState.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.ConnectState);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.DisconnectButton);
            this.Controls.Add(this.ConnectButton);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.OmronDataTypeComboBox);
            this.Controls.Add(this.portTextBox);
            this.Controls.Add(this.ipTextBox);
            this.Name = "Form1";
            this.Text = "Form1";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.TextBox ipTextBox;
        private System.Windows.Forms.TextBox portTextBox;
        private System.Windows.Forms.ComboBox OmronDataTypeComboBox;
        private System.Windows.Forms.Button ConnectButton;
        private System.Windows.Forms.Button DisconnectButton;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button ReadButton;
        private System.Windows.Forms.ComboBox DataTypeComboBox1;
        private System.Windows.Forms.TextBox RCountTextBox;
        private System.Windows.Forms.TextBox RAddressTextBox;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button WriteButton;
        private System.Windows.Forms.ComboBox DataTypeComboBox2;
        private System.Windows.Forms.TextBox WValueTextBox;
        private System.Windows.Forms.TextBox WAddressTextBox;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Button ConnectState;
        private System.Windows.Forms.Label WritedStateLabel;
    }
}

