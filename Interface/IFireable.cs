using UnityEngine;

namespace Blaster.Interface
{
    public interface IFireable
    {
        void Fire(Vector3 direction);
        void Reload();
        bool CanFire { get; }
    }
}