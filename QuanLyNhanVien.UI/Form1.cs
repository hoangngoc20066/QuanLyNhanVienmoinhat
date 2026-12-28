using System.Diagnostics;
using System.Globalization;
using QuanLyNhanVien.BLL;
using QuanLyNhanVien.DAL.Entities;

namespace QuanLyNhanVien.UI;

public partial class Form1 : Form
{
    private readonly EmployeeService _service;

    public Form1() : this(new EmployeeService()) { }

    internal Form1(EmployeeService service)
    {
        _service = service;
        InitializeComponent();
    }

    private void Form1_Load(object? sender, EventArgs e)
    {
        if (DesignMode)
            return;

        try
        {
            _service.InitializeDatabase();
            LoadEmployees();
        }
        catch (Exception ex)
        {
            ShowDatabaseError(ex);
        }
    }

    private void LoadEmployees(IEnumerable<Employee>? employees = null)
    {
        var list = employees ?? _service.GetAll();
        listView1.BeginUpdate();
        try
        {
            listView1.Items.Clear();
            foreach (var employee in list)
            {
                var item = new ListViewItem(employee.MSNV) { Tag = employee };
                item.SubItems.Add(employee.TenNV);
                item.SubItems.Add(employee.LuongCB.ToString("N0", CultureInfo.InvariantCulture));
                listView1.Items.Add(item);
            }
        }
        finally
        {
            listView1.EndUpdate();
        }
    }

    private void button1_Click(object? sender, EventArgs e)
    {
        using var dialog = new Form2(_service);
        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            RefreshEmployees();
            MessageBox.Show(this, "Thêm nhân viên thành công!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    private void button2_Click(object? sender, EventArgs e)
    {
        if (listView1.SelectedItems.Count == 0 || listView1.SelectedItems[0].Tag is not Employee employee)
        {
            MessageBox.Show(this, "Vui lòng chọn nhân viên cần sửa!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var salary = employee.LuongCB.ToString("#,0.##", CultureInfo.InvariantCulture);
        using var dialog = new Form2(_service, employee.MSNV, employee.TenNV, salary);
        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            RefreshEmployees();
            MessageBox.Show(this, "Cập nhật thông tin nhân viên thành công!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    private void button3_Click(object? sender, EventArgs e)
    {
        if (listView1.SelectedItems.Count == 0 || listView1.SelectedItems[0].Tag is not Employee employee)
        {
            MessageBox.Show(this, "Vui lòng chọn nhân viên cần xóa!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var confirmation = MessageBox.Show(this, $"Bạn có chắc chắn muốn xóa nhân viên {employee.MSNV} - {employee.TenNV}?", "Xác nhận",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
        if (confirmation != DialogResult.Yes)
            return;

        try
        {
            var result = _service.Delete(employee.MSNV);
            if (!result.Success)
            {
                MessageBox.Show(this, result.Message, "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            LoadEmployees();
            MessageBox.Show(this, "Xóa nhân viên thành công!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            ShowDatabaseError(ex);
        }
    }

    private void btnTimKiem_Click(object? sender, EventArgs e)
    {
        try
        {
            var results = _service.Search(txtTimKiem.Text);
            LoadEmployees(results);
            if (results.Count == 0)
            {
                MessageBox.Show(this, "Không tìm thấy nhân viên phù hợp.", "Kết quả tìm kiếm",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        catch (Exception ex)
        {
            ShowDatabaseError(ex);
        }
    }

    private void btnLamMoi_Click(object? sender, EventArgs e)
    {
        txtTimKiem.Clear();
        RefreshEmployees();
    }

    private void txtTimKiem_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            btnTimKiem_Click(sender, e);
        }
    }

    private void button4_Click(object? sender, EventArgs e) => Close();

    private void RefreshEmployees()
    {
        try
        {
            LoadEmployees();
        }
        catch (Exception ex)
        {
            ShowDatabaseError(ex);
        }
    }

    private void ShowDatabaseError(Exception ex)
    {
        Debug.WriteLine(ex);
        MessageBox.Show(this,
            "Không thể truy cập cơ sở dữ liệu. Hãy kiểm tra dịch vụ SQL Server và chuỗi kết nối trong AppDbContext.cs.",
            "Lỗi cơ sở dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    private void lblStudentInfo_Click(object sender, EventArgs e)
    {

    }
}
