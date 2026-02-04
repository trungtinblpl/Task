using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Blaster.Sound
{
    // Service chịu trách nhiệm phát và quản lý âm thanh trong game, sound effect (gameplay) và UI sound
    public class SoundService
    {
        private SoundSO soundScriptableObject;
        private AudioSource audioEffects;
        private AudioSource uiSound;

        public SoundService(SoundSO soundScriptableObject, AudioSource audioEffectsSource, AudioSource uiSound)
        {
            this.soundScriptableObject = soundScriptableObject;
            audioEffects = audioEffectsSource;
            this.uiSound = uiSound;
        }

        public void PlaySoundEffects(SoundType soundType, bool loopSound = false)
        {
            PlaySound(audioEffects, soundType, loopSound);
        }

        public void PlayUISound(SoundType soundType, bool loopSound = false)
        {
            PlaySound(uiSound, soundType, loopSound);
        }

        /// <summary>
        /// Hàm phát âm thanh thông qua AudioSource
        /// </summary>
        private void PlaySound(AudioSource audioSource, SoundType soundType, bool loopSound)
        {
            GameSound gameSound = GetSoundClip(soundType);
            AudioClip clip = null;

            if (gameSound.audioClip != null)
            {
                clip = gameSound.audioClip;
                audioSource.volume = gameSound.volume;
            }

            if (clip != null)
            {
                audioSource.loop = loopSound;
                audioSource.clip = clip;
                audioSource.Play();
            }
        }

        public void StopUISound()
        {
            if (uiSound.isPlaying)
                uiSound.Stop();
        }

        /// <summary>
        /// Tìm audio clip tương ứng với SoundType trong ScriptableObject
        /// </summary>
        private GameSound GetSoundClip(SoundType soundType)
        {
            return Array.Find(soundScriptableObject.audioList, item => item.soundType == soundType);
        }
    }
}