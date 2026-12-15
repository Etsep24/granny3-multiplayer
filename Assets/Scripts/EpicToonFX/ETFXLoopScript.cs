using System.Collections;
using UnityEngine;

namespace EpicToonFX
{
    public class ETFXLoopScript : MonoBehaviour
    {
        public GameObject chosenEffect;
        public float loopTimeLimit = 1.2f;

        [Header("Spawn without")]
        public bool spawnWithoutLight = true;
        public bool spawnWithoutSound = true;

        private void Start()
        {
            PlayEffect();
        }

        public void PlayEffect()
        {
            StartCoroutine(EffectLoop());
        }

        private IEnumerator EffectLoop()
        {
            if (chosenEffect == null) yield break;

            GameObject effectPlayer = Instantiate(chosenEffect, transform.position, transform.rotation);
            if (spawnWithoutLight)
            {
                var l = effectPlayer.GetComponent<Light>();
                if (l != null) l.enabled = false;
            }
            if (spawnWithoutSound)
            {
                var a = effectPlayer.GetComponent<AudioSource>();
                if (a != null) a.enabled = false;
            }

            yield return new WaitForSeconds(Mathf.Max(0.2f, loopTimeLimit));
            Destroy(effectPlayer);
            PlayEffect();
        }
    }
}
