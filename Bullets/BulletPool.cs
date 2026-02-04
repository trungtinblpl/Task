using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using Blaster.Interface;
using Blaster.Utilities;
using Blaster.Sound;
using Blaster.Effect;


namespace Blaster.Bullet
{
    public class BulletPool : GenericObjectPool<BulletController>
    {
        private BulletView bulletView;
        private Transform bulletContainer;
        private BulletSO bulletSO;
        private IObjectPoolHandler<BulletController> objectPoolHandler;

        private SoundService sound_Service;
        private EffectService effect_Service;


        public BulletPool(BulletView bulletView, BulletSO bulletSO, IObjectPoolHandler<BulletController> objectPoolHandler,
        SoundService soundService, EffectService effectService)
        {
            this.bulletView = bulletView;
            this.bulletSO = bulletSO;
            this.objectPoolHandler = objectPoolHandler;
            this.sound_Service = soundService;
            this.effect_Service = effectService;

            // Tạo container để gom toàn bộ bullet 
            this.bulletContainer = new GameObject("Bullet Container").transform;
        }


        /// <summary>
        /// Tạo mới một BulletController khi pool thiếu item
        /// </summary>
        protected override BulletController CreateItem()
        {
            return new BulletController(bulletView,
            bulletContainer, bulletSO,
            objectPoolHandler, sound_Service,
            effect_Service);
        }

        /// <summary>
        /// Lấy một bullet từ pool để sử dụng
        /// </summary>
        public BulletController GetBullet()
        {
            BulletController bullet = GetItem();
            return bullet;
        }
    }

}

