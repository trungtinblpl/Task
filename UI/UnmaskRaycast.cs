using UnityEngine;

namespace Blaster.UI
{
    public class UnmaskRaycast : MonoBehaviour, ICanvasRaycastFilter
    {
        public bool IsRaycastLocationValid(Vector2 sp, Camera eventCamera)
        {
            // Trả về false để cú click xuyên qua lỗ sáng xuống vật thể bên dưới
            return false;
        }
    }
}