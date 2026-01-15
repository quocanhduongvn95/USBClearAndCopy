using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace USBClearAndCopy
{
    public partial class FormFindLog : Form
    {
        public FormFindLog()
        {
            InitializeComponent();
        }

        private void btnChoseFoder_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog())
            {
                // Thiết lập tiêu đề cho cửa sổ
                folderBrowserDialog.Description = "Chọn thư mục bạn muốn mở";

                // Hiển thị cửa sổ chọn thư mục
                if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
                {
                    // Lấy đường dẫn thư mục đã chọn
                    string selectedPath = folderBrowserDialog.SelectedPath;
                    // gán vào txb_FloderPath
                    txbFloderPath.Text = selectedPath;

                    // 🔥 LƯU LẠI CHO LẦN SAU
                    Properties.Settings.Default.LogPath = selectedPath;
                    Properties.Settings.Default.Save();

                }
            }
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txb_TenFileCanTim.Text))
            {
                MessageBox.Show("Vui lòng nhập tên tệp cần tìm.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txbFloderPath.Text) ||
                !Directory.Exists(txbFloderPath.Text))
            {
                MessageBox.Show("Thư mục không tồn tại.");
                return;
            }

            listBoxResults.Items.Clear();
            btnFind.Enabled = false;
            // đổi màu btnFind để nhận biết đang tìm kiếm
            btnFind.BackColor = Color.Red;

            string folder = txbFloderPath.Text;
            string keyword = txb_TenFileCanTim.Text;

            Thread t = new Thread(() =>
            {
                SearchFilesSafe(folder, keyword);

                Invoke(new Action(() =>
                {
                    btnFind.Enabled = true;
                    if (listBoxResults.Items.Count == 0)
                        MessageBox.Show("Không tìm thấy tệp nào.");
                }));
            });
            // đặt lại màu btnFind
            btnFind.BackColor = SystemColors.Control;
            t.IsBackground = true;
            t.Start();
        }
        void SearchFilesSafe(string rootPath, string keyword)
        {
            try
            {
                foreach (string file in Directory.EnumerateFiles(rootPath, "*" + keyword + "*"))
                {
                    Invoke(new Action(() =>
                    {
                        listBoxResults.Items.Add(file);
                    }));
                }

                foreach (string dir in Directory.EnumerateDirectories(rootPath))
                {
                    SearchFilesSafe(dir, keyword);
                }
            }
            catch
            {
                // bỏ qua thư mục không truy cập được
            }
        }

        private void btnCopyToDesktop_Click(object sender, EventArgs e)
        {
            string desktopBasePath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop); // Đường dẫn đến Desktop
            // Kiểm tra xem có tệp nào được chọn trong ListBox không
            if (listBoxResults.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn một tệp để sao chép.");
                return;
            }

            string selectedFilePath = listBoxResults.SelectedItem.ToString(); // Lấy đường dẫn tệp đã chọn

            // Tạo thư mục mới trên Desktop theo tên tệp
            string newFolderName = Path.GetFileNameWithoutExtension(selectedFilePath); // Lấy tên tệp không có phần mở rộng
            string newFolderPath = Path.Combine(desktopBasePath, newFolderName);
            Directory.CreateDirectory(newFolderPath); // Tạo thư mục nếu chưa tồn tại

            // Đường dẫn tệp đích
            string destinationFilePath = Path.Combine(newFolderPath, Path.GetFileName(selectedFilePath));

            try
            {
                // Sao chép tệp vào thư mục mới
                File.Copy(selectedFilePath, destinationFilePath, true); // true để ghi đè nếu tệp đã tồn tại
                MessageBox.Show("Tệp đã được sao chép vào thư mục: " + newFolderPath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void FormFindLog_Load(object sender, EventArgs e)
        {
            txbFloderPath.Text = Properties.Settings.Default.LogPath;
        }

        private void label1_Click(object sender, EventArgs e)
        {
            txbFloderPath.Text = "\\\\172.18.3.189\\e\\LOG";
            //mở tiếp đường dẫn trên để chọn FOLder chính xác
            string networkPath = txbFloderPath.Text.Trim();

            using (FolderBrowserDialog dlg = new FolderBrowserDialog())
            {
                dlg.Description = "Chọn thư mục chính xác";

                // 🔥 TÌM ĐƯỜNG DẪN TỒN TẠI GẦN NHẤT
                string startPath = networkPath;

                while (!string.IsNullOrEmpty(startPath) && !Directory.Exists(startPath))
                {
                    startPath = Path.GetDirectoryName(startPath);
                }

                if (!string.IsNullOrEmpty(startPath))
                    dlg.SelectedPath = startPath;

                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    txbFloderPath.Text = dlg.SelectedPath;
                   // 🔥 LƯU LẠI CHO LẦN SAU
                    Properties.Settings.Default.LogPath = dlg.SelectedPath;
                    Properties.Settings.Default.Save();
                }
            }


        }

        private void listBoxResults_DoubleClick(object sender, EventArgs e)
        {
            if (listBoxResults.SelectedItem == null)
                return;

            string filePath = listBoxResults.SelectedItem.ToString();

            if (!File.Exists(filePath))
            {
                MessageBox.Show("File không tồn tại.");
                return;
            }

            // 🔥 MỞ EXPLORER + CHỌN FILE
            Process.Start("explorer.exe", "/select,\"" + filePath + "\"");
        }
    }
}
