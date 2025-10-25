using System;
using System.IO;
using System.Windows.Forms;

namespace Lab02
{
    public partial class Bai7 : Form
    {
        public Bai7()
        {
            InitializeComponent();
            DriveInfo[] drives = DriveInfo.GetDrives();
            foreach (DriveInfo drive in drives)
            {
                pathdisk = drive.Name;
                TreeNode root = new TreeNode(pathdisk);
                TreeDirectory.Nodes.Add(root);
                if (drive.Name == "D:\\") // duyệt ổ D do ổ C duyệt lâu 
                {
                    LoadExplorer(root);
                }
                root.Text = drive.VolumeLabel + " (" + pathdisk + ")";
                root.Name = drive.Name;
            }
        }

        string pathdisk;

        void LoadExplorer(TreeNode root)
        {
            if (root == null)
            {
                return;
            }
            try
            {
                DirectoryInfo[] listfolder = new DirectoryInfo(root.Text).GetDirectories();
                string[] listfile = Directory.GetFiles(root.Text);
                foreach (string item in listfile)
                {
                    FileInfo file = new FileInfo(item);
                    TreeNode filenode = new TreeNode(item);
                    root.Nodes.Add(filenode);
                    filenode.Name = item;
                    filenode.Text = file.Name;
                }
                foreach (DirectoryInfo item in listfolder)
                {
                    if (Directory.Exists(item.FullName))
                    {
                        TreeNode folder = new TreeNode(item.FullName);
                        root.Nodes.Add(folder);
                        LoadExplorer(folder);
                        folder.Name = item.FullName;
                        folder.Text = item.Name;
                    }
                }
            }
            catch
            {
                return;
            }
        }

        private void treeDirectory_NodeMouseDoubleClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            TreeNode node = e.Node;
            FileAttributes attr = File.GetAttributes(node.Name);
            while (!attr.HasFlag(FileAttributes.Directory) || node != null)
            {
                try
                {
                    attr = File.GetAttributes(node.Name);
                }
                catch (System.NullReferenceException)
                {
                    break;
                }
                node = node.NextNode;
            }
        }

        private void treeDirectory_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {

            TreeNode node = e.Node;
            FileAttributes attr = File.GetAttributes(node.Name);
            if (!attr.HasFlag(FileAttributes.Directory))
            {
                try
                {
                    FileInfo fileInfo = new FileInfo(node.Name);
                    if (fileInfo.Extension == ".png" || fileInfo.Extension == ".jpg")
                    {
                        FilePictureContent.Visible = true;
                        txtFileContent.Visible = false;
                        FilePictureContent.Load(node.Name);
                    }
                    else if (fileInfo.Extension == ".txt")
                    {
                        FilePictureContent.Visible = false;
                        txtFileContent.Visible = true;
                        FileStream fs = new FileStream(node.Name, FileMode.Open, FileAccess.Read);
                        StreamReader reader = new StreamReader(fs);
                        txtFileContent.Text = reader.ReadToEnd();
                        reader.Close();
                        fs.Close();
                    }
                    else if (fileInfo.Extension == ".docx" || fileInfo.Extension == ".doc")
                    {
                        FilePictureContent.Visible = false;
                        txtFileContent.Visible = true;
                        txtFileContent.Text = "Đang mở file Word...";

                        try
                        {
                            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
                            {
                                FileName = node.Name,
                                UseShellExecute = true
                            });
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Không thể mở file Word: " + ex.Message);
                        }
                    }


                    else if (fileInfo.Extension == ".pdf")
                    {
                        FilePictureContent.Visible = false;
                        txtFileContent.Visible = true;
                        txtFileContent.Text = "Đang mở file PDF...";

                        try
                        {
                            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
                            {
                                FileName = node.Name,
                                UseShellExecute = true
                            });
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Không thể mở file PDF: " + ex.Message);
                        }
                    }


                }
                catch (System.ArgumentException)
                {
                    MessageBox.Show("Not a picture file.", "Notice");
                }
            }
        }

        private void TreeDirectory_AfterSelect(object sender, TreeViewEventArgs e)
        {

        }
    }
}
