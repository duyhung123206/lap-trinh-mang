using System.Collections.Generic;

namespace FormClient
{
    public static class TaiKhoanStore
    {
        private static Dictionary<string, string> accounts = new Dictionary<string, string>()
        {
            { "admin", "123" },
            { "nam", "123" },
            { "hieu", "123" }
        };

        public static bool DangNhap(string username, string password)
        {
            return accounts.ContainsKey(username) && accounts[username] == password;
        }

        public static bool DangKy(string username, string password)
        {
            if (accounts.ContainsKey(username))
                return false;

            accounts.Add(username, password);
            return true;
        }
    }
}
