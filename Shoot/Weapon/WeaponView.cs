using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using Blaster.Interface;
using Blaster.DOT.Weapon;
using HighlightPlus;
using DG.Tweening;

namespace Blaster.Weapon
{
    public class WeaponView : MonoBehaviour, IPointerDownHandler
    {
        [SerializeField] private Transform gunPoint;
        [SerializeField] private Renderer weaponRenderer;
        [SerializeField] private TMPro.TMP_Text hitText;
        [SerializeField] private Transform outTarget;

        // thêm tham chiếu cho thanh nối
        [Header("Linked Visual")]
        [SerializeField] private LineRenderer lineRenderer;

        [Header("Recoil Animation")]
        [SerializeField] private float recoilDuration = 0.1f;
        [SerializeField] private float recoilStrength = 0.2f; // độ giật khi bắn
        [SerializeField] private int recoilVibrato = 5; // độ rung

        public WeaponController Controller;

        public Transform GunPoint => gunPoint;
        public Transform OutTarget => outTarget;
        public WalkController walkController;

        [SerializeField] private HighlightEffect highlightEffect;

        private void Awake()
        {
            if (highlightEffect == null)
            {
                highlightEffect = GetComponentInChildren<HighlightEffect>();
            }
        }

        public void OnPointerDown(PointerEventData pointerEventData)
        {
            if (Controller != null)
            {
                if (Controller.CheckWeaponInTopRow()) ;
            }
        }

        // public void SetColor(Color color)
        // {
        //     weaponRenderer.material.color = color;
        // }

        public void SetMaterial(Material material)
        {
            weaponRenderer.material = material;
        }

        public void SetOutlineActive(bool active)
        {
            if (highlightEffect == null) return;

            // Dùng thuộc tính highlighted để bật/tắt outline
            highlightEffect.highlighted = active;
        }

        public void SetHitText(string text)
        {
            if (hitText.text != text)    // chỉ update khi khác
                hitText.text = text;

            if (Controller.GetTargetType().name == "UnknownType")
            {
                hitText.text = "";
                return;
            }
        }

        public void PlayRecoil()
        {
            // Dừng các hiệu ứng rung cũ để tránh bị cộng dồn vị trí sai lệch
            transform.DOKill(true);

            // Dùng Punch Position để tạo cảm giác giật lùi và nảy lại
            transform.DOPunchPosition(new Vector3(0, 0, -recoilStrength), recoilDuration, recoilVibrato);
        }

        public void PlaySmoked()
        {
            Controller?.OnWeaponFireEffect();
            PlayRecoil();
            // Debug.Log("play smoke");
        }

        //
        public void PlayLockedShake()
        {
            // Sử dụng Coroutine để rung Transform của súng
            StartCoroutine(ShakeCoroutine());
        }

        private IEnumerator ShakeCoroutine()
        {
            Vector3 originalPos = transform.localPosition;
            float elapsed = 0f;
            float duration = 0.2f; // Rung trong 0.2 giây
            float magnitude = 0.15f; // Độ mạnh của rung

            while (elapsed < duration)
            {
                float x = UnityEngine.Random.Range(-1f, 1f) * magnitude;
                float y = UnityEngine.Random.Range(-1f, 1f) * magnitude;

                transform.localPosition = new Vector3(originalPos.x + x, originalPos.y + y, originalPos.z);
                elapsed += Time.deltaTime;
                yield return null;
            }
            transform.localPosition = originalPos;
        }

        public void SetDimState(bool isDim)
        {
            float targetAlpha = isDim ? 0.4f : 1f; // Độ mờ 0.4 khi bị chặn, 1.0 khi On Top

            // Chỉnh màu cho Material (Weapon)
            if (weaponRenderer != null)
            {
                Color col = weaponRenderer.material.color;
                col.a = targetAlpha;
                weaponRenderer.material.color = col;

                if (Controller != null && Controller.CurrentWeaponState == WeaponState.Waiting)
                {
                    SetOutlineActive(!isDim);
                }
            }

            // Chỉnh màu cho Text (Số đạn)
            if (hitText != null)
            {
                Color txtCol = hitText.color;
                txtCol.a = targetAlpha;
                hitText.color = txtCol;
            }

            // Chỉnh màu cho thanh nối
            if (lineRenderer != null)
            {
                if (Controller != null && Controller.LinkPartner != null)
                {
                    UpdateLinkVisual(Controller.LinkPartner.GetTransform().position);
                }
            }
        }

        public void UpdateLinkVisual(Vector3? partnerPosition)
        {
            if (lineRenderer == null || partnerPosition == null)
            {
                if (lineRenderer != null) lineRenderer.enabled = false;
                return;
            }

            // mỗi bên vẽ một nửa
            lineRenderer.enabled = true;

            // điểm giữa của 2 súng
            Vector3 startPos = transform.position;
            Vector3 endPos = partnerPosition.Value;

            // điểm giữa (midpoint)
            Vector3 midPoint = (startPos + endPos) / 2f;

            // vẽ dây từ súng này tới điểm giữa
            lineRenderer.SetPosition(0, startPos);
            lineRenderer.SetPosition(1, endPos);

            // tô màu dây, lấy theo màu súng
            if (weaponRenderer != null)
            {
                Color myColor = weaponRenderer.material.color;
                lineRenderer.startColor = myColor;
                lineRenderer.endColor = myColor;
            }
        }

        private void Update()
        {
            // Kiểm tra Controller có null không
            if (Controller == null) return;

            // Kiểm tra LinkPartner có tồn tại và View của nó có hợp lệ không
            if (Controller.LinkPartner != null && Controller.LinkPartner.IsViewValid())
            {
                Transform partnerTf = Controller.LinkPartner.GetTransform();

                // Kiểm tra Transform có tồn tại không
                if (partnerTf != null)
                {
                    Vector3 partnerPos = partnerTf.position;
                    UpdateLinkVisual(partnerPos);
                }
                else
                {
                    UpdateLinkVisual(null);
                }
            }
            else
            {
                UpdateLinkVisual(null);
            }
        }
    }
}

