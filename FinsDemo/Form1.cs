using System;
using System.Windows.Forms;

namespace FinsDemo
{
    public partial class Form1 : Form
    {
        private OmronFins plc;
        public Form1()
        {
            InitializeComponent();
            this.comboBox1.SelectedIndex = 0;
            this.OmronDataTypeComboBox.SelectedIndex = 2;
            this.DataTypeComboBox1.SelectedIndex = 0;
            this.DataTypeComboBox2.SelectedIndex = 0;
        }

        private void ConnectButton_Click(object sender, EventArgs e)
        {
            try
            {
                // 创建PLC通信实例
                plc = OmronPlcCommunication.Create(comboBox1.SelectedItem.ToString(), ipTextBox.Text, int.Parse(portTextBox.Text));

                // 连接到PLC
                if (plc.Connect())
                {
                    Console.WriteLine("成功连接到PLC");
                    OmronDateType.Type = (DateType)OmronDataTypeComboBox.SelectedIndex;
                    SetCtrlWhenOpen();
                }
                else
                {
                    Console.WriteLine("连接PLC失败");
                    SetCtrlWhenClose();
                    MessageBox.Show("连接PLC失败");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"发生错误: {ex.Message}");
                SetCtrlWhenClose();
                MessageBox.Show($"发生错误: {ex.Message}");
            }
        }

        private void SetCtrlWhenOpen()
        {
            ConnectState.BackColor = System.Drawing.Color.Green;
            ConnectButton.Enabled = false;
            DisconnectButton.Enabled = true;
            comboBox1.Enabled = false;
            ipTextBox.Enabled = false;
            portTextBox.Enabled = false;
            OmronDataTypeComboBox.Enabled = false;
            RAddressTextBox.Enabled = true;
            RCountTextBox.Enabled = true;
            ReadButton.Enabled = true;
            DataTypeComboBox1.Enabled = true;
            WAddressTextBox.Enabled = true;
            WValueTextBox.Enabled = true;
            WriteButton.Enabled = true;
            DataTypeComboBox2.Enabled = true;
        }
        private void SetCtrlWhenClose()
        {
            ConnectState.BackColor = System.Drawing.Color.Red;
            ConnectButton.Enabled = true;
            DisconnectButton.Enabled = false;
            comboBox1.Enabled = true;
            ipTextBox.Enabled = true;
            portTextBox.Enabled = true;
            OmronDataTypeComboBox.Enabled = true;
            RAddressTextBox.Enabled = false;
            RCountTextBox.Enabled = false;
            ReadButton.Enabled = false;
            DataTypeComboBox1.Enabled = false;
            WAddressTextBox.Enabled = false;
            WValueTextBox.Enabled = false;
            WriteButton.Enabled = false;
            DataTypeComboBox2.Enabled = false;
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (plc != null)
            {
                plc.Disconnect();
                SetCtrlWhenClose();
            }
        }

        private void DisconnectButton_Click(object sender, EventArgs e)
        {
            if (plc != null)
            {
                plc.Disconnect();
                SetCtrlWhenClose();
            }
        }
        private void Print<T>(T[] arr, ushort address, ushort count = 1)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                this.listBox1.Items.Add($"{DateTime.Now} [D{address + i}]  {arr[i]}");
                this.listBox1.SelectedIndex = this.listBox1.Items.Count-1;
                this.listBox1.SelectedIndex = -1;
                Console.WriteLine($"D{address + i}: {arr[i]}");
            }

        }
        private void ReadButton_Click(object sender, EventArgs e)
        {
            try
            {
                ushort address = ushort.Parse(RAddressTextBox.Text);
                ushort count = ushort.Parse(RCountTextBox.Text);
                switch (DataTypeComboBox1.SelectedItem)
                {
                    case "Short": Print(plc.ReadDMShort(address, count), address, count); break;
                    case "Ushort": Print(plc.ReadDMUshort(address, count), address, count); break;
                    case "Int": Print(plc.ReadDMInt(address, count), address, count); break;
                    case "Uint": Print(plc.ReadDMUint(address, count), address, count); break;
                    case "Float": Print(plc.ReadDMFloat(address, count), address, count); break;
                    case "Double": Print(plc.ReadDMDouble(address, count), address, count); break;
                    case "String":
                        string[] str = new string[1];
                        str[0] = plc.ReadDMString(address, count);
                        Print(str, address, count);
                        break;
                    default: throw new AccessViolationException(nameof(DataTypeComboBox1.SelectedItem));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"发生错误: {ex.Message}");
                MessageBox.Show($"发生错误: {ex.Message}");
            }
        }

        private void WriteButton_Click(object sender, EventArgs e)
        {
            try
            {
                bool flag = false;
                ushort address = ushort.Parse(WAddressTextBox.Text);
                var value = WValueTextBox.Text;
                switch (DataTypeComboBox2.SelectedItem)
                {
                    case "Short": flag=plc.WriteShort(address,Convert.ToInt16(value)); break;
                    case "Ushort": flag = plc.WriteUshort(address, Convert.ToUInt16(value)); break;
                    case "Int": flag = plc.WriteInt(address, Convert.ToInt32(value)); break;
                    case "Uint": flag = plc.WriteUint(address, Convert.ToUInt32(value)); break;
                    case "Float": flag = plc.WriteFloat(address, Convert.ToSingle(value)); break;
                    case "Double": flag = plc.WriteDouble(address, Convert.ToDouble(value)); break;
                    case "String": flag = plc.WriteString(address, Convert.ToString(value)); break;
                    default: throw new AccessViolationException(nameof(DataTypeComboBox1.SelectedItem));
                }
                if (flag)
                {
                    WritedStateLabel.Text = "Write Success";
                    WritedStateLabel.BackColor = System.Drawing.Color.Green;
                }
                else
                {
                    WritedStateLabel.Text = "Write Fail";
                    WritedStateLabel.BackColor = System.Drawing.Color.Red;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"发生错误: {ex.Message}");
                MessageBox.Show($"发生错误: {ex.Message}");
            }
        }
    }
}
