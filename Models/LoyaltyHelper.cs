namespace Project.Models
{
    public enum UserRank
    {
        Dong,
        Bac,
        Vang,
        KimCuong
    }

    public static class LoyaltyHelper
    {
        public static UserRank GetRank(decimal tongChiTieu)
        {
            if (tongChiTieu >= 50000000) return UserRank.KimCuong;
            if (tongChiTieu >= 20000000) return UserRank.Vang;
            if (tongChiTieu >= 5000000) return UserRank.Bac;
            return UserRank.Dong;
        }

        public static decimal GetDiscountRate(decimal tongChiTieu)
        {
            var rank = GetRank(tongChiTieu);
            return rank switch
            {
                UserRank.KimCuong => 0.10m,
                UserRank.Vang => 0.05m,
                UserRank.Bac => 0.02m,
                _ => 0.00m
            };
        }

        public static string GetRankName(UserRank rank)
        {
            return rank switch
            {
                UserRank.KimCuong => "Kim Cương",
                UserRank.Vang => "Vàng",
                UserRank.Bac => "Bạc",
                _ => "Đồng"
            };
        }

        public static string GetRankBadge(UserRank rank)
        {
            return rank switch
            {
                UserRank.KimCuong => "💎",
                UserRank.Vang => "🏆",
                UserRank.Bac => "🥈",
                _ => "🥉"
            };
        }

        public static string GetRankColor(UserRank rank)
        {
            return rank switch
            {
                UserRank.KimCuong => "#b9f2ff", // Diamond blueish
                UserRank.Vang => "#ffd700",    // Gold
                UserRank.Bac => "#c0c0c0",     // Silver
                _ => "#cd7f32"             // Bronze
            };
        }

        public static bool HasFreeExpressShipping(UserRank rank)
        {
            return rank == UserRank.Vang || rank == UserRank.KimCuong;
        }
    }
}
