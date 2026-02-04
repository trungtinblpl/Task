using System;
using System.Collections.Generic;
using UnityEngine;

namespace Blaster.Effect
{
    public class EffectService
    {
        private readonly EffectSO effectSO;
        private readonly Transform uiRoot;
        private readonly Transform worldRoot;

        private Dictionary<EffectType, GameObject> loopEffects = new();

        public EffectService(EffectSO effectSO, Transform uiRoot, Transform worldRoot)
        {
            this.effectSO = effectSO;
            this.uiRoot = uiRoot;
            this.worldRoot = worldRoot;
        }

        public void PlayEffect(EffectType type, Vector3 position, Transform overrideParent = null)
        {
            EffectPrefab fx = GetEffect(type);

            if (fx.prefab == null)
            {
                return;
            }

            // Xác định Parent, ưu tiên overrideParent
            // nếu không có parent thì tự phân loại thuộc uiRoot hoặc worldRoot dựa trên config SO
            Transform parent = overrideParent;
            if (parent == null)
                parent = fx.isUIEffect ? uiRoot : worldRoot;

            // Instantiate
            GameObject obj = UnityEngine.Object.Instantiate(
                fx.prefab,
                position,
                fx.prefab.transform.rotation,
                parent
            );

            // Nếu gắn vào Parent cụ thể, thì đưa 3 trục về toạ độ 0
            if (overrideParent != null)
            {
                obj.transform.localPosition = Vector3.zero;
            }

            // Check vòng đời của Effect. Nếu có Component EffectView thì EffectView tự xử lý (bật hoặc tắt)
            EffectView view = obj.GetComponent<EffectView>();
            if (view != null)
            {
                view.InitAndPlay(fx.lifeTime);
            }
            else
            {
                // Ngược lại thì dùng Destroy để xoá
                UnityEngine.Object.Destroy(obj, fx.lifeTime);
            }
        }


        // LOOP EFFECT
        public void PlayLoopEffect(EffectType type, Vector3 position)
        {
            // Chặn khởi tạo chồng chéo cho cùng một loại hiệu ứng lặp
            if (loopEffects.ContainsKey(type))
                return;

            EffectPrefab fx = GetEffect(type);

            Transform parent = fx.isUIEffect ? uiRoot : worldRoot;

            GameObject obj = UnityEngine.Object.Instantiate(
                fx.prefab, position, fx.prefab.transform.rotation, parent);

            obj.GetComponent<EffectView>()?.InitLoop();

            loopEffects[type] = obj;
        }

        public void StopLoopEffect(EffectType type)
        {
            if (!loopEffects.ContainsKey(type))
                return;

            UnityEngine.Object.Destroy(loopEffects[type]);
            loopEffects.Remove(type);
        }

        private EffectPrefab GetEffect(EffectType type)
        {
            return Array.Find(effectSO.effects, fx => fx.effectType == type);
        }
    }
}
