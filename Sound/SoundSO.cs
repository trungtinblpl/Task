using UnityEngine;
using System;

namespace Blaster.Sound
{

    [CreateAssetMenu(fileName = "SoundSO", menuName = "ScriptableObjects/SoundScriptableObject")]
    public class SoundSO : ScriptableObject
    {
        public GameSound[] audioList;
    }

    [Serializable]
    public struct GameSound
    {
        public SoundType soundType;
        public AudioClip audioClip;

        [Range(0, 1)]
        public float volume;
    }
}

