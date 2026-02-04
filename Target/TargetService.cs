using UnityEngine;
using Blaster.Grid;
using Blaster.Targets;
using Blaster.Event;
using Blaster.Sound;
using System;
using System.Collections.Generic;

namespace Blaster.Target
{
    public class TargetService
    {
        private GridService grid_Service;
        private EventManager event_Manager;
        private SoundService sound_Service;

        private ParticleSystem smoke_Particle;
        private List<TargetController> targets = new List<TargetController>();
        private TargetSO target_SO;
        private int target_Count = 0;

        public TargetService(TargetSO targetSO, ParticleSystem smokeParticle)
        {
            target_SO = targetSO;
            smoke_Particle = smokeParticle;
        }

        public void Init(GridService gridService, EventManager enventManager, SoundService soundService)
        {
            this.grid_Service = gridService;
            this.event_Manager = enventManager;
            this.sound_Service = soundService;
        }

        public TargetController CreateTarget(TargetSO targetSO, Transform container)
        {
            TargetController targetController = new TargetController(targetSO, this, container);
            targets.Add(targetController);
            target_Count++;
            return targetController;
        }

        public void RemoveTarget(TargetController targetController)
        {
            ShowSmokeEffect(targetController.GetTransform().position);
            sound_Service.PlaySoundEffects(SoundType.TargetPop);
            grid_Service.DestroyBottomTile(targetController.GridColumn);
            targets.Remove(targetController);
            // Debug.Log("target remove");
            UpdatePigCount();

            int destroyed = target_Count - targets.Count;
            float progress = (float)destroyed / target_Count;
            event_Manager.OnUpdateProgress.InvokeEvent(progress);

            if (targets.Count == 0)
            {
                event_Manager.OnGameEnd.InvokeEvent(true);
            }
        }

        public void ShowSmokeEffect(Vector3 position)
        {
            var tempSmoke = GameObject.Instantiate(smoke_Particle, position, Quaternion.identity);
            Vector3 finalPos = position;
            position.z = -1f;
            tempSmoke.transform.position = finalPos;
            tempSmoke.Play();
            GameObject.Destroy(tempSmoke.gameObject, 1f);
        }

        public void ResetTargets()
        {
            foreach (var target in targets)
            {
                GameObject.Destroy(target.GetTransform().gameObject);
            }
            targets.Clear();
        }

        public void ResetTargetCount()
        {
            target_Count = 0;
        }

        public void UpdatePigCount()
        {
            int count = 0;
            foreach (var target in targets)
            {
                if (target != null && target.TargetType != null && target.TargetType.IsFreeHitTarget)
                {
                    count++;
                }
            }
            event_Manager.OnUpdatePigCount.InvokeEvent(count);
        }
    }

}
