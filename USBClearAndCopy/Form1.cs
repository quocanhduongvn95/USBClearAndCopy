
using Shell32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace USBClearAndCopy
{
    public partial class FormUSBCopy : Form
    {
        public FormUSBCopy()
        {
            InitializeComponent();
        }

        private void FormUSBCopy_Load(object sender, EventArgs e)
        {
            RefreshUSBList();
            txb_NewNameUSB.Text = "USB00";
            // Load last folder from settings
            txb_PathFolder.Text = Properties.Settings.Default.LastFolder;


        }
        private void RefreshUSBList()
        {
            // Clear existing items
            combo_USBDrives.Items.Clear();

            // Get USB drives
            var usbDrives = DriveInfo.GetDrives()
                .Where(d => d.DriveType == DriveType.Removable && d.IsReady);

            foreach (var drive in usbDrives)
            {
                // Add the drive name and its label (if available)
                string displayName = string.IsNullOrWhiteSpace(drive.VolumeLabel)
                    ? drive.Name
                    : $"{drive.VolumeLabel} ({drive.Name})";

                combo_USBDrives.Items.Add(displayName);
            }
        }

        private void btnFresh_Click(object sender, EventArgs e)
        {
            RefreshUSBList();
        }

        private void btnDelteAll_Click(object sender, EventArgs e)
        {
            // combo_USBDrives không được để trống
            if (combo_USBDrives.SelectedItem == null)
            {
                txbLog.Text += $"[{DateTime.Now}] Lỗi: Vui lòng chọn ổ USB để xóa dữ liệu.\r\n";
                return;
            }else
            {
                // Lấy tên ổ USB đã chọn từ combo_USBDrives
                string selectedDrive = combo_USBDrives.SelectedItem?.ToString();
                // Tách ký tự ổ đĩa từ chuỗi (lấy "D:" từ "AP2-SDM-00028 (D:\)")
                string driveLetter = selectedDrive.Substring(selectedDrive.IndexOf('(') + 1, 2);
                // Xóa dữ liệu trong ổ USB
                ClearFolderForce(driveLetter + "\\");
                //ghi log
                txbLog.Text += $"[{DateTime.Now}] Đã xóa dữ liệu trong USB: {driveLetter}\r\n";
            }    
            
        }

        private void btnChangeNameUSB_Click(object sender, EventArgs e)
        {
            // Lấy tên ổ USB đã chọn từ combo_USBDrives
            string selectedDrive = combo_USBDrives.SelectedItem?.ToString();
            string newName = txb_NewNameUSB.Text.Trim();

            // Kiểm tra xem người dùng đã chọn ổ USB và nhập tên mới chưa
            if (string.IsNullOrEmpty(selectedDrive) || string.IsNullOrEmpty(newName))
            {
                txbLog.Text += $"[{DateTime.Now}] Lỗi: Vui lòng chọn ổ USB và nhập tên mới.\r\n";
                
                return;
            }

            // Tách ký tự ổ đĩa từ tên ổ
          // string driveLetter = selectedDrive.Substring(0, 2); // Lấy ký tự ổ (ví dụ: "D:\")
                                                                // Tách ký tự ổ đĩa từ chuỗi (lấy "D:" từ "AP2-SDM-00028 (D:\)")
            string driveLetter = selectedDrive.Substring(selectedDrive.IndexOf('(') + 1, 2); // Lấy "D:"
            try
            {
                // Thiết lập thuộc tính VolumeLabel để đổi tên ổ USB
                DriveInfo drive = new DriveInfo(driveLetter);

                // Kiểm tra xem ổ có phải là USB không
                if (drive.DriveType != DriveType.Removable)
                {
                    // Hiển thị thông báo lỗi nếu không phải ổ USB
                    txbLog.Text += $"[{DateTime.Now}] Lỗi: Ổ đã chọn không phải là ổ USB.\r\n";
                    
                    return;
                }

                // Đổi tên ổ USB
                drive.VolumeLabel = newName;
                txbLog.Text += $"[{DateTime.Now}] Thành công: Đã đổi tên ổ USB thành '{newName}'.\r\n";
               // Cập nhật lại danh sách ổ USB trong ComboBox
                RefreshUSBList();
                //hiển thị lại tên đã đổi
                combo_USBDrives.SelectedItem = $"{newName} ({driveLetter}\\)";


            }
            catch (UnauthorizedAccessException)
            {
                txbLog.Text += $"[{DateTime.Now}] Lỗi: Không có quyền truy cập để đổi tên ổ USB.\r\n";
               
            }
            catch (IOException ex)
            {
                txbLog.Text += $"[{DateTime.Now}] Lỗi: Lỗi khi đổi tên ổ USB: {ex.Message}\r\n";
                
            }
            catch (Exception ex)
            {
                txbLog.Text += $"[{DateTime.Now}] Lỗi: Đã xảy ra lỗi không xác định: {ex.Message}\r\n";
                
            }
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
                    txb_PathFolder.Text = selectedPath;
                    txbLog.Text += $"[{DateTime.Now}] Bạn đã chọn thư mục: {selectedPath}\r\n";
                    // 🔥 LƯU LẠI CHO LẦN SAU
                    Properties.Settings.Default.LastFolder = selectedPath;
                    Properties.Settings.Default.Save();

                }
            }
        }

       
        // SAO CHÉP BẰNG WINDOWS SHELL (HIỆU QUẢ HƠN)
        void CopyByWindows(string sourcePath, string destPath)
        {
            Shell shell = new Shell();

            Shell32.Folder sourceFolder = shell.NameSpace(sourcePath);
            Shell32.Folder destFolder = shell.NameSpace(destPath);

            if (sourceFolder == null || destFolder == null)
                return;

            // COPY 1 LẦN → 1 PROGRESS BAR
            destFolder.CopyHere(sourceFolder.Items(), 16);

        }

        private void combo_USBDrives_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Lấy ký tự ổ đĩa từ mục đã chọn
            string driveLetter = GetDriveLetterFromCombo();
            if (driveLetter == null) return;
            // Hiển thị tên hiện tại của ổ USB trong TextBox
            try
            {
                DriveInfo drive = new DriveInfo(driveLetter);
                //đếm số thư mục và file trong USB
                int folderCount = Directory.GetDirectories(driveLetter + "\\").Length;
                int fileCount = Directory.GetFiles(driveLetter + "\\").Length;
                //
                // Hiển thị số thư mục trong USB trong log

                txbLog.Text += $"[{DateTime.Now}] USB : {drive.VolumeLabel} có {folderCount} thư mục, " +
                    $"{fileCount} File \r\n";


            }
            catch (Exception ex)
            {
                txbLog.Text += $"[{DateTime.Now}] Lỗi: Không thể lấy tên ổ USB: {ex.Message}\r\n";
            }
            // đổi tên nút nhấn delete và delete & copy , change button text
            btnDelteAll.Text = $"Xóa USB ({driveLetter})";
            btn_DelteAndCopy.Text = $"Xóa và sao chép USB ({driveLetter})";


            btnChangeNameUSB.Text = $"Đổi tên USB ({driveLetter})";

        }
        // XÓA BẰNG WINDOWS SHELL (KHÔNG QUA THÙNG RÁC)
        

        void ClearFolderForce(string path)
        {
            foreach (string dir in Directory.GetDirectories(path))
                Directory.Delete(dir, true);

            foreach (string file in Directory.GetFiles(path))
                File.Delete(file);
            // Ghi log
           // txbLog.Text += $"[{DateTime.Now}] Đã xóa dữ liệu trong USB: {path}\r\n";
        }
        // LẤY KÝ TỰ Ổ ĐĨA TỪ COMBOBOX
        string GetDriveLetterFromCombo()
        {
            if (combo_USBDrives.SelectedItem == null)
                return null;

            string s = combo_USBDrives.SelectedItem.ToString();
            return s.Substring(s.IndexOf('(') + 1, 2); // "E:"
        }
       
        

        private void btn_DelteAndCopy_Click(object sender, EventArgs e)
        {
            string drive = GetDriveLetterFromCombo();
            if (drive == null) return;

            RunShellJob(() =>
            {
                ClearFolderForce(drive + "\\");
                CopyByWindows(txb_PathFolder.Text, drive);
            });

            txbLog.Text += $"[{DateTime.Now}] Đã giao job c cho USB {drive}\r\n";
        }
        private void btnCoppy_Click(object sender, EventArgs e)
        {
            // txb_PathFolder khong đuoc để trống
            if(string.IsNullOrWhiteSpace(txb_PathFolder.Text))
            {
                txbLog.Text += $"[{DateTime.Now}] Lỗi: Vui lòng chọn thư mục nguồn để sao chép.\r\n";
                return;
            }else
            {   
            string sourceDirectory = txb_PathFolder.Text; // Thay thế với đường dẫn thực tế
            string destinationDrive = combo_USBDrives.SelectedItem?.ToString();
            // Tách ký tự ổ đĩa từ chuỗi (lấy "D:" từ "AP2-SDM-00028 (D:\)")
            string destDriveLetter = destinationDrive.Substring(destinationDrive.IndexOf('(') + 1, 2);
            CopyByWindows(sourceDirectory, destDriveLetter);
            txbLog.Text += $"[{DateTime.Now}] Đã sao chép dữ liệu từ '{sourceDirectory}' đến '{destDriveLetter}'\r\n";
            }

        }

        void RunShellJob(Action job)
        {
            Thread t = new Thread(() =>
            {
                try
                {
                    job();
                }
                catch { }
            });

            t.SetApartmentState(ApartmentState.STA);
            t.IsBackground = true;
            t.Start();
        }

        private void tìmLOGToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //mở FormFindLog
            FormFindLog formFindLog = new FormFindLog();
            formFindLog.ShowDialog();
        }
    }
}
