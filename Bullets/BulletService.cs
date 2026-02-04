using Blaster.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Blaster.Sound;
using Blaster.Effect;


namespace Blaster.Bullet
{
    // Service quản lý Bullet trong game:
    //  Cấp phát bullet từ pool
    //  Theo dõi bullet đang active
    //  Update chuyển động bullet
    //  Nhận bullet trả về từ controller

    public class BulletService : IObjectPoolHandler<BulletController>
    {
        // Danh sách các bullet đang hoạt động trong scene
        private List<BulletController> activeBullets = new List<BulletController>();

        private BulletPool bulletPool;

        public BulletPool BulletPool => bulletPool;

        public BulletService(BulletSO bulletSO, SoundService soundService, EffectService effectService)
        {
            bulletPool = new BulletPool(bulletSO.BulletView, bulletSO, this, soundService, effectService);
        }

        /// <summary>
        /// Lấy một bullet từ pool và đưa vào danh sách active
        /// </summary>
        public BulletController GetBullet()
        {
            var bullet = bulletPool.GetBullet();
            activeBullets.Add(bullet);
            return bullet;
        }


        public void ReturnItem(BulletController item)
        {
            activeBullets.Remove(item);
            bulletPool.ReturnItem(item);
        }

        /// <summary>
        /// Update toàn bộ bullet đang hoạt động
        /// </summary>
        public void UpdateAllBullets()
        {
            for (int i = 0; i < activeBullets.Count; i++)
            {
                activeBullets[i].UpdateBulletMotion();
            }
        }

    }
}

