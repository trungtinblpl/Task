using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Blaster.Bullet
{
    public class BulletView : MonoBehaviour
    {
        public BulletController BulletController;

        private void Update() { }

        // private void OnTriggerEnter2D(Collider2D collision) => BulletController?.OnBulletEnteredTrigger(collision.gameObject);

        private void OnTriggerEnter(Collider collision)
        {
            BulletController?.OnBulletEnteredTrigger(collision.gameObject);
        }
    }

}
