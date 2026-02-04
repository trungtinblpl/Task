using UnityEngine;

namespace Blaster.Effect
{
    // View chịu trách nhiệm điều khiển vòng đời và trạng thái hiển thị của Effect
    // (play, loop, destroy)
    public class EffectView : MonoBehaviour
    {
        // Vòng đời của effect sẽ tự kết thúc sau lifeTime
        public void InitAndPlay(float lifeTime)
        {
            ParticleSystem ps = GetComponent<ParticleSystem>();
            if (ps != null)
            {
                ps.Play();
            }

            Destroy(gameObject, lifeTime);
        }

        // Khởi tạo hiệu ứng lặp (loop), không tự huỷ. EffectService sẽ tự báo huỷ
        public void InitLoop()
        {
            ParticleSystem ps = GetComponent<ParticleSystem>();
            if (ps != null)
            {
                // Loop cho ParticleSystem tại runtime
                var main = ps.main;
                main.loop = true;
                ps.Play();
            }
        }
    }
}
