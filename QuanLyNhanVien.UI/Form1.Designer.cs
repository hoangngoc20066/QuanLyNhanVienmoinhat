#nullable enable
namespace QuanLyNhanVien.UI
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer? components = null;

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
            listView1 = new ListView();
            MSNV = new ColumnHeader();
            TenNV = new ColumnHeader();
            LuongCB = new ColumnHeader();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            txtTimKiem = new TextBox();
            btnTimKiem = new Button();
            btnLamMoi = new Button();
            SuspendLayout();
            // 
            // listView1
            // 
            listView1.Columns.AddRange(new ColumnHeader[] { MSNV, TenNV, LuongCB });
            listView1.FullRowSelect = true;
            listView1.Location = new Point(26, 118);
            listView1.Margin = new Padding(6, 7, 6, 7);
            listView1.MultiSelect = false;
            listView1.Name = "listView1";
            listView1.Size = new Size(1272, 821);
            listView1.TabIndex = 3;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.View = View.Details;
            // 
            // MSNV
            // 
            MSNV.Text = "MSNV";
            MSNV.Width = 160;
            // 
            // TenNV
            // 
            TenNV.Text = "Tên NV";
            TenNV.Width = 250;
            // 
            // LuongCB
            // 
            LuongCB.Text = "Lương CB";
            LuongCB.Width = 160;
            // 
            // button1
            // 
            button1.Location = new Point(1343, 118);
            button1.Margin = new Padding(6, 7, 6, 7);
            button1.Name = "button1";
            button1.Size = new Size(238, 79);
            button1.TabIndex = 4;
            button1.Text = "Thêm";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(1343, 226);
            button2.Margin = new Padding(6, 7, 6, 7);
            button2.Name = "button2";
            button2.Size = new Size(238, 79);
            button2.TabIndex = 5;
            button2.Text = "Sửa";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(1343, 335);
            button3.Margin = new Padding(6, 7, 6, 7);
            button3.Name = "button3";
            button3.Size = new Size(238, 79);
            button3.TabIndex = 6;
            button3.Text = "Xóa";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.Location = new Point(1343, 443);
            button4.Margin = new Padding(6, 7, 6, 7);
            button4.Name = "button4";
            button4.Size = new Size(238, 79);
            button4.TabIndex = 7;
            button4.Text = "Thoát";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(26, 34);
            txtTimKiem.Margin = new Padding(6, 7, 6, 7);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.PlaceholderText = "Nhập MSNV hoặc Tên NV để tìm...";
            txtTimKiem.Size = new Size(840, 39);
            txtTimKiem.TabIndex = 0;
            txtTimKiem.KeyDown += txtTimKiem_KeyDown;
            // 
            // btnTimKiem
            // 
            btnTimKiem.Location = new Point(884, 30);
            btnTimKiem.Margin = new Padding(6, 7, 6, 7);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(199, 66);
            btnTimKiem.TabIndex = 1;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = true;
            btnTimKiem.Click += btnTimKiem_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Location = new Point(1096, 30);
            btnLamMoi.Margin = new Padding(6, 7, 6, 7);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(206, 66);
            btnLamMoi.TabIndex = 2;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1647, 1083);
            Controls.Add(btnLamMoi);
            Controls.Add(btnTimKiem);
            Controls.Add(txtTimKiem);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(listView1);
            Margin = new Padding(6, 7, 6, 7);
            Name = "Form1";
            Text = "Quản lý nhân viên - Hồ Hoàng Ngọc (24800600630)";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListView listView1 = null!;
        private System.Windows.Forms.ColumnHeader MSNV = null!;
        private System.Windows.Forms.ColumnHeader TenNV = null!;
        private System.Windows.Forms.ColumnHeader LuongCB = null!;
        private System.Windows.Forms.Button button1 = null!;
        private System.Windows.Forms.Button button2 = null!;
        private System.Windows.Forms.Button button3 = null!;
        private System.Windows.Forms.Button button4 = null!;
        private System.Windows.Forms.TextBox txtTimKiem = null!;
        private System.Windows.Forms.Button btnTimKiem = null!;
        private System.Windows.Forms.Button btnLamMoi = null!;
        private System.Windows.Forms.Label lblStudentInfo = null!;
    }
}
