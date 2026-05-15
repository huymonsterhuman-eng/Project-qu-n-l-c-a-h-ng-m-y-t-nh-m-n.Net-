using QLCuaHangMayTinh.BLL;
using QLCuaHangMayTinh.Models;

namespace QLCuaHangMayTinh.UI;

public partial class frmUserDetail : Form
{
    private readonly UserBLL _userBLL = new();
    private readonly int _userID;

    public frmUserDetail(int userID)
    {
        _userID = userID;
        InitializeComponent();
    }

    private void frmUserDetail_Load(object sender, EventArgs e)
    {
        if (_userID == 0)
        {
            lblTitle.Text = "Thêm Người Dùng";
        }
        else
        {
            lblTitle.Text = "Sửa Thông Tin Người Dùng";
            lblPassword.Text = "Mật khẩu mới:";
            lblPwdHint.Text = "Để trống nếu không đổi";
            LoadUser();
        }
    }

    private void LoadUser()
    {
        try
        {
            var users = _userBLL.GetAll();
            var user  = users.FirstOrDefault(u => u.UserID == _userID);
            if (user == null) { Close(); return; }
            txtUsername.Text      = user.Username;
            txtUsername.ReadOnly  = true;
            txtFullName.Text      = user.FullName;
            cmbRole.SelectedItem  = user.Role;

            // Không cho phép đổi vai trò của tài khoản 'admin'
            if (user.Username.Equals("admin", StringComparison.OrdinalIgnoreCase))
            {
                cmbRole.Enabled = false;
                cmbRole.BackColor = Color.FromArgb(245, 245, 245);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
            if (_userID == 0)
            {
                var newUser = new User
                {
                    Username = txtUsername.Text.Trim(),
                    FullName = txtFullName.Text.Trim(),
                    Role     = cmbRole.SelectedItem?.ToString() ?? "Staff",
                    IsActive = true
                };
                _userBLL.Add(newUser, txtPassword.Text);
                MessageBox.Show("Thêm người dùng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                var updUser = new User
                {
                    UserID   = _userID,
                    Username = txtUsername.Text.Trim(),
                    FullName = txtFullName.Text.Trim(),
                    Role     = cmbRole.SelectedItem?.ToString() ?? "Staff"
                };
                _userBLL.Update(updUser);

                if (!string.IsNullOrWhiteSpace(txtPassword.Text))
                {
                    if (txtPassword.Text.Length < 6)
                        throw new Exception("Mật khẩu mới phải có ít nhất 6 ký tự.");
                    _userBLL.AdminResetPassword(_userID, txtPassword.Text);
                }
                MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex) { MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void btnCancel_Click(object sender, EventArgs e) => Close();
}
