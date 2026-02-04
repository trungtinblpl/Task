using UnityEngine;
using Blaster.Interface;
using Blaster.Sound;
using Blaster.Effect;

namespace Blaster.Bullet
{
    public class BulletController
    {
        private BulletView bullet_View;
        private BulletSO bullet_SO;
        private Vector3 bullet_Director;
        private IObjectPoolHandler<BulletController> object_PoolHandler;

        // Giới hạn không gian để thu hồi bullet
        private Vector2 min_Bound = new Vector2(-8, -8);
        private Vector2 max_Bound = new Vector2(5, 5);

        // Mục tiêu bullet bay tới
        private Vector3 _target;
        private SoundService sound_Service;
        private EffectService effect_Service;


        public BulletController(BulletView bulletView, Transform bullet_Container, BulletSO bulletSO,
        IObjectPoolHandler<BulletController> objectPoolHandler, SoundService soundService, EffectService effectService)
        {
            this.bullet_View = GameObject.Instantiate(bulletView, bullet_Container);
            this.bullet_SO = bulletSO;
            this.object_PoolHandler = objectPoolHandler;
            this.bullet_View.BulletController = this;
            this.sound_Service = soundService;
            this.effect_Service = effectService;
        }

        public void ConfigureBullet(Vector3 position, Vector3 direction, Vector3 target)
        {
            bullet_View.gameObject.SetActive(true); // active bullet in scene
            bullet_View.transform.position = position; // shooting point position

            Vector3 bulletPos = position;
            position.z = target.z;
            bullet_View.transform.position = bulletPos;

            bullet_Director = direction.normalized; // shooting direction
            SetTarget(target);
            sound_Service.PlaySoundEffects(SoundType.Bullet);

            effect_Service.PlayEffect(bullet_SO.BulletEffect, position, bullet_View.transform);
        }

        public void SetTarget(Vector3 target)
        {
            this._target = target;
        }

        public void UpdateBulletMotion()
        {
            if (bullet_View.gameObject.activeSelf)
            {
                bullet_View.transform.Translate(Time.deltaTime * bullet_SO.Speed * bullet_Director);

                // Nếu bullet <= 1 target, trả về pool
                if (Vector2.Distance(bullet_View.transform.position, _target) <= 1f)
                {
                    bullet_View.gameObject.SetActive(false);
                    object_PoolHandler.ReturnItem(this);
                    return;
                }
                CheckBulletOutOfScene();
            }
        }

        public void CheckBulletOutOfScene()
        {
            if (bullet_View.transform.position.x > max_Bound.x ||
            bullet_View.transform.position.y > max_Bound.y ||
            bullet_View.transform.position.x < min_Bound.x ||
            bullet_View.transform.position.y < min_Bound.y)
            {
                bullet_View.gameObject.SetActive(false);
                object_PoolHandler.ReturnItem(this);
            }
        }

        public void OnBulletEnteredTrigger(GameObject collision)
        {
            if (collision.GetComponent<IDamageable>() != null)
            {
                // Gọi hàm gây sát thương 
                collision.GetComponent<IDamageable>().TakeDamage(bullet_SO.Damage);
            }
        }
    }
}


