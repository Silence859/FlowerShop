namespace FlowerShop
{
    public static class Session
    {
        public static int UserId { get; set; }
        public static string Login { get; set; } = "";
        public static string FullName { get; set; } = "";
        public static string RoleCode { get; set; } = "";
        public static string RoleName { get; set; } = "";
        public static int? ShopId { get; set; }

        public static bool IsAdmin => RoleCode == "admin";
        public static bool IsAnalyst => RoleCode == "analyst";
        public static bool IsManager => RoleCode == "manager";
        public static bool IsFlorist => RoleCode == "florist";
        public static bool IsSeller => RoleCode == "seller";

        public static void Clear()
        {
            UserId = 0; 
            Login = ""; 
            FullName = ""; 
            RoleCode = ""; 
            RoleName = ""; 
            ShopId = null;
        }
    }
}
