using QLCuaHangMayTinh.BLL;
using QLCuaHangMayTinh.Models;

namespace QLCuaHangMayTinh.UI;

public partial class frmUserManagement : Form
{
    private readonly UserBLL _userBLL = new();
    private List<User> _users = new();

    public frmUserManagement() { InitializeComponent(); }

    private void frmUserManagement_Load(object sender, EventArgs e) => LoadUsers();

    private void LoadUsers()
    {
        try
        {
            _users = _userBLL.GetAll();
            ApplyFilter();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ApplyFilter()
    {
        var filtered = _users.AsEnumerable();

        string keyword = txtSearch.Text.Trim().ToLower();
        if (!string.IsNullOrEmpty(keyword))
            filtered = filtered.Where(u =>
                u.Username.ToLower().Contains(keyword) ||
                u.FullName.ToLower().Contains(keyword));

        string role = cmbRole.SelectedItem?.ToString() ?? "";
        if (role != "-- Tất cả --")
            filtered = filtered.Where(u => u.Role == role);

        dgvUsers.DataSource = filtered.ToList();
        lblCount.Text = $"Hiển thị: {dgvUsers.RowCount} user";
        HighlightRows();
    }

    private void HighlightRows()
    {
        foreach (DataGridViewRow row in dgvUsers.Rows)
        {
            if (row.DataBoundItem is not User u) continue;
            row.DefaultCellStyle.BackColor = u.IsActive ? Color.White : Color.FromArgb(245, 245, 245);
            row.DefaultCellStyle.ForeColor = u.IsActive ? Color.Black : Color.Gray;
        }
    }

    private void btnAdd_Click(object sender, EventArgs e)
    {
        using var dlg = new frmUserDetail(0);
        if (dlg.ShowDialog() == DialogResult.OK) LoadUsers();
    }

    private void btnEdit_Click(object sender, EventArgs e)
    {
        var user = GetSelected();
        if (user == null) { Warn("Vui lòng chọn người dùng."); return; }
        using var dlg = new frmUserDetail(user.UserID);
        if (dlg.ShowDialog() == DialogResult.OK) LoadUsers();
    }

    private void btnToggle_Click(object sender, EventArgs e)
    {
        var user = GetSelected();
        if (user == null) { Warn("Vui lòng chọn người dùng."); return; }
        if (user.UserID == SessionManager.CurrentUser!.UserID)
        {
            Warn("Không thể vô hiệu hóa tài khoản đang đăng nhập.");
            return;
        }
        string action = user.IsActive ? "vô hiệu hóa" : "kích hoạt";
        if (MessageBox.Show($"Bạn có muốn {action} tài khoản '{user.Username}'?", "Xác nhận",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        try
        {
            _userBLL.SetActive(user.UserID, !user.IsActive);
            LoadUsers();
        }
        catch (Exception ex) { MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void btnResetPwd_Click(object sender, EventArgs e)
    {
        var user = GetSelected();
        if (user == null) { Warn("Vui lòng chọn người dùng."); return; }
        using var dlg = new frmResetPassword(user.UserID, user.Username);
        dlg.ShowDialog();
    }

    private void btnSearch_Click(object sender, EventArgs e) => ApplyFilter();
    private void btnReset_Click(object sender, EventArgs e)
    {
        txtSearch.Clear();
        cmbRole.SelectedIndex = 0;
        ApplyFilter();
    }
    private void btnRefresh_Click(object sender, EventArgs e) => LoadUsers();

    private void btnDelete_Click(object sender, EventArgs e)
    {
        var user = GetSelected();
        if (user == null) { Warn("Vui lòng chọn tài khoản cần xóa."); return; }

        if (MessageBox.Show(
            $"Xóa vĩnh viễn tài khoản '{user.Username}'?\nHành động này không thể hoàn tác.",
            "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        try
        {
            _userBLL.Delete(user.UserID, SessionManager.CurrentUser!.UserID);
            MessageBox.Show("Đã xóa tài khoản.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadUsers();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi: {ex.Message}", "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private User? GetSelected() =>
        dgvUsers.SelectedRows.Count > 0 ? dgvUsers.SelectedRows[0].DataBoundItem as User : null;

    private static void Warn(string msg) =>
        MessageBox.Show(msg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
}
