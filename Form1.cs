using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FolderCleanup
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            comboBox1.Items.Add("%temp%");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string filePath = textBox_folder.Text;
                Task.Run(() =>
                {
                    disableButton();
                    FolderCleanUtils.CleanFolder(filePath);
                    enableButton();
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"未知错误: {ex.ToString()}", "严重错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void enableButton()
        {
            this.Invoke(new Action(() =>
            {
                button1.Enabled = true;
                button2.Enabled = true;
            }));
        }

        private void disableButton()
        {
            this.Invoke(new Action(() =>
            {
                button1.Enabled = false;
                button2.Enabled = false;
            }));
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.textBox_folder.Text = comboBox1.Text.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string filePath = textBox_folder.Text;
            Task.Run(() =>
            {
                disableButton();
                string stringResult = FileSizeScanner.ScanAndListDirectories(filePath);
                this.Invoke(new Action(() =>
                {
                    textBox_log.Text = stringResult;
                }));
                enableButton();
            });
            
        }
    }
}
