using QLCuaHangMayTinh.Models;

namespace QLCuaHangMayTinh.UI;

public static class SessionManager
{
    public static User? CurrentUser { get; set; }
    public static bool IsAdmin => CurrentUser?.Role == "Admin";
}
