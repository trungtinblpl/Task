using Blaster.Grid;
using Blaster.Targets;
using Blaster.Weapon;
using System.Collections;
using UnityEngine;
using DG.Tweening;

namespace Blaster.Target
{
    public class TargetController : IGridObject
    {
        private float _health;
        private int grid_Column;
        private bool is_Active = false;
        private bool is_Locked = false;
        private TargetSO target_SO;
        private TargetView target_View;
        private TargetService target_Service;
        private TargetType target_Type;

        public bool IsActive { get => is_Active; set => is_Active = value; }
        public int GridColumn { get => grid_Column; set => grid_Column = value; }
        public bool IsLocked { get => is_Locked; set => is_Locked = value; }
        public WeaponController TargetLockedBy { get; set; }
        public bool IsTargetHit { get; set; }
        public int TargetCountHit { get; set; }

        public TargetType TargetType { get => target_Type; set => target_Type = value; }

        public TargetController(TargetSO targetSO, TargetService targetService, Transform container)
        {
            target_SO = targetSO;
            this.target_View = GameObject.Instantiate(targetSO.TargetPrefab, container);
            this.target_View.Controller = this;

            _health = target_SO.Health;

            this.target_Service = targetService;
            target_Type = target_SO.TargetType;
            SetMaterial(target_SO.TargetType.Material);
        }

        public virtual void TakeDamage(float dame)
        {
            if (!is_Active) return;

            bool isPig = target_SO.TargetType.IsFreeHitTarget;

            _health -= dame;

            if (_health <= 0)
            {
                is_Active = false;
                target_Service.RemoveTarget(this);

                target_View.PlayDestroyEffect(isPig, () =>
                {
                    if (target_View != null) GameObject.Destroy(target_View.gameObject);
                });
            }
            else
            {
                if (isPig)
                {
                    // Pig phình to và tắt chữ Z
                    target_View.StopSleepEffect();
                    target_View.PuffUp();

                    // Rung khi bị bắn
                    target_View.transform.DOComplete();
                    target_View.transform.DOShakePosition(0.1f, 0.15f, 3);
                    target_View.transform.DOShakeScale(0.15f, 0.1f);
                }
                else
                {
                    target_View.transform.DOShakePosition(0.1f, 0.1f);
                }
            }
        }

        public Transform GetTransform() => target_View != null ? target_View.transform : null;

        public void SetMaterial(Material material) => target_View.SetMaterial(material);

        public void SetLocalPosition(Vector3 position) => target_View.transform.localPosition = position;

        public void SetLocalScale(Vector3 scale) => target_View.transform.localScale = scale;
    }
}
