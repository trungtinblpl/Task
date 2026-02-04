using UnityEngine;

namespace Blaster.Weapon
{
    public class ShooterStageController
    {
        private ShooterStageView shooter_StageView;
        public ShooterStageView View => shooter_StageView;
        public bool IsFilled { get; set; } // if weapon have in stage, it's true
        public bool IsActive { get; set; } // stage is active or not
        public WeaponController WeaponController { get; set; }
        public Vector2 Position { get; set; } // set restor position

        public ShooterStageController(ShooterStageView shooterStageView, Transform container)
        {
            shooter_StageView = GameObject.Instantiate(shooterStageView, container);
            shooter_StageView.Controller = this;
        }

        public void SetLocalPosition(Vector3 position)
        {
            shooter_StageView.transform.localPosition = position;
        }

        public void Destroy()
        {
            GameObject.Destroy(shooter_StageView.gameObject);
        }
    }
}

