using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SP_CourseWork
{
    public partial class Form1 : Form
    {
        static bool isRunning = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void browserButton_Click(object sender, EventArgs e)
        {
            if (folderBrowserDialog1.ShowDialog(this) == DialogResult.OK)
            {
                folderPathTtextBox.Text = folderBrowserDialog1.SelectedPath;
            }
        }

        private (string, string, int) ProcessFile(string filePath)
        {
            string wordToFind = wordTextBox.Text;
            if (string.IsNullOrEmpty(wordToFind)) return (Path.GetFileName(filePath), filePath, 0);
            wordToFind = caseCheckBox.Checked ? wordToFind : wordToFind.ToLower();
            string text = "";
            try
            {
                text = File.ReadAllText(filePath);
                text = caseCheckBox.Checked ? text : text.ToLower();
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message, "Проблеми з читанням файла", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            int countEnerence = 0;

            if (wholeWordCheckBox.Checked)
            {
                countEnerence = text.Split(' ').Count(w => w.Trim() == wordToFind);
            }
            else
            {
                int startIndex = 0;
                while (true)
                {
                    startIndex = text.IndexOf(wordToFind, startIndex);
                    if (startIndex == -1)
                        break;
                    startIndex++;
                    countEnerence++;
                }
            }
            


            return (Path.GetFileName(filePath), filePath, countEnerence);
        } 

        private async void startButton_Click(object sender, EventArgs e)
        {
            isRunning = true;
            startButton.Enabled = false;

            try
            {
                DirectoryInfo mainDir;
                try
                {
                    mainDir = new DirectoryInfo(folderPathTtextBox.Text);
                    if (!mainDir.Exists || mainDir == null) throw new ArgumentException();
                }
                catch (Exception)
                {
                    MessageBox.Show("Такого шляху не існує!", "Неправельний шлях", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string[] files = await Task.Run(() => Directory.GetFiles(mainDir.FullName, "*", SearchOption.AllDirectories));

                string report = "";
                int i = 0;
                foreach (string file in files)
                {
                    var info = await Task.Run(() => ProcessFile(file));
                    i++;
                    progressBar1.Value = (int)((double)i / files.Length * 100);
                    report += $"Назва файлу: {info.Item1}\nШлях до файлу: {info.Item2}\nКількість входження слова: {info.Item3}\n\n";
                }

                File.WriteAllText("report.txt", report);
                MessageBox.Show("Успішно!", "Обробка завершена", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            finally
            {
                isRunning = false;
                startButton.Enabled = true;
            }

            
        }
    }
}
