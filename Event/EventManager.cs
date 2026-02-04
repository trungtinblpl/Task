using Blaster.Target;
using System.Collections.Generic;
using UnityEngine;

namespace Blaster.Event
{
    public class EventManager
    {
        //game event
        [Header("Game Event")]
        public EventController<int> OnGameStart { get; private set; }
        public EventController<bool> OnGameEnd { get; private set; }
        public EventController<float> OnUpdateProgress { get; private set; }
        public EventController<int> OnUpdatePigCount { get; private set; }

        public EventController<float> OnUpdateNewBlock { get; private set; }

        [Header("GameService Event")]
        public EventController<List<TargetController>> OnTargetLoaded { get; private set; }
        public EventController<TargetController> OnNewColumnTarget { get; private set; }
        public EventController<TargetController> OnTargetRemoved { get; private set; }

        public EventController<int> OnMapSelected { get; private set; }
        public EventController<int> OnWaveStart { get; private set; }
        public EventController<bool> OnGameOver { get; private set; }

        public EventManager()
        {
            OnGameStart = new EventController<int>();
            OnGameEnd = new EventController<bool>();
            OnUpdateProgress = new EventController<float>();
            OnUpdatePigCount = new EventController<int>();

            OnUpdateNewBlock = new EventController<float>();

            OnGameOver = new EventController<bool>();
            OnWaveStart = new EventController<int>();
            OnMapSelected = new EventController<int>();

            OnTargetRemoved = new EventController<TargetController>();
            OnNewColumnTarget = new EventController<TargetController>();
            OnTargetLoaded = new EventController<List<TargetController>>();
        }
    }
}
