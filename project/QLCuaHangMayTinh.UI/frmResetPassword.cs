using QLCuaHangMayTinh.BLL;

namespace QLCuaHangMayTinh.UI;

public partial class frmResetPassword : Form
{
    private readonly UserBLL _userBLL = new();
    private readonly int    _userID;

    public frmResetPassword(int userID, string username)
    {
        _userID = userID;
        InitializeComponent();
        lblInfo.Text = $"Tài khoản: {username}";
    }

    private void btnSave_Click(object sender, EventArgs e)
    {
        string newPwd     = txtNew.Text;
        string confirmPwd = txtConfirm.Text;

        if (string.IsNullOrWhiteSpace(newPwd) || newPwd.Length < 6)
        {
            MessageBox.Show("Mật khẩu mới phải có ít nhất 6 ký tự.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (newPwd != confirmPwd)
        {
            MessageBox.Show("Mật khẩu xác nhận không khớp.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        try
        {
            _userBLL.AdminResetPassword(_userID, newPwd);
            MessageBox.Show("Đặt lại mật khẩu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Close();
        }
        catch (Exception ex) { MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void btnCancel_Click(object sender, EventArgs e) => Close();
}
