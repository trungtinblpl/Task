using System.Collections.Generic;
using Blaster.Targets;

namespace Blaster.Weapon
{
    public class WeaponQuotaManager
    {
        // Lưu trữ số lượng còn lại của mỗi màu
        private Dictionary<TargetType, int> _remainingQuota;

        public WeaponQuotaManager(Dictionary<TargetType, int> levelDefinition)
        {
            // Khởi tạo Quota dựa trên Level Data
            _remainingQuota = new Dictionary<TargetType, int>(levelDefinition);
        }

        // Kiểm tra xem màu này còn lượt random không
        public bool IsColorAllowed(TargetType type)
        {
            return _remainingQuota.ContainsKey(type) && _remainingQuota[type] > 0;
        }

        // Giảm Quota sau khi màu này được random thành công
        public void UseColor(TargetType type)
        {
            if (_remainingQuota.ContainsKey(type) && _remainingQuota[type] > 0)
            {
                _remainingQuota[type]--;
            }
        }
    }
}
