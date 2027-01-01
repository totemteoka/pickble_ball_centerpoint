namespace Pickle
{
    /// Lúc nào được tự hiện quảng cáo toàn màn hình. Người mới không thấy, người đã mua gói bỏ quảng cáo không thấy, và hai lần luôn cách nhau đủ lâu.
    public class AdPlan
    {
        public const int First = 5, Gap = 3, BoostMinutes = 10; public const double Rest = 240;   // First: số trận đầu không có quảng cáo; Rest: giây
        public int total, since; double last = double.NegativeInfinity;
        public AdPlan(int played) { total = played; }
        /// Vừa xong một trận.
        public void Match() { total++; since++; }
        /// proud: khoảnh khắc vui lớn như vô địch thì để yên cho người chơi tận hưởng.
        public bool Pop(double now, bool noAds, bool proud) => !noAds && !proud && total > First && since >= Gap && now - last >= Rest;
        /// Vừa xem xong một quảng cáo bất kỳ, kể cả loại tự chọn xem: đếm lại từ đầu.
        public void Seen(double now) { since = 0; last = now; }
    }
}
