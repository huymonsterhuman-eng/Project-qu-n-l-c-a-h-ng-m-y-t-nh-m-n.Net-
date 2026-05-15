namespace QLCuaHangMayTinh.UI;

public class frmPlaceholder : Form
{
    public frmPlaceholder(string title)
    {
        BackColor = Color.FromArgb(245, 245, 245);
        var lbl = new Label
        {
            Text      = $"[ {title} ]\nChức năng đang được phát triển...",
            Font      = new Font("Segoe UI", 13F),
            ForeColor = Color.Gray,
            TextAlign = ContentAlignment.MiddleCenter,
            Dock      = DockStyle.Fill
        };
        Controls.Add(lbl);
    }
}
