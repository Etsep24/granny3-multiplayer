using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using Granny3OSP.UI;

namespace Granny3OSP.Core
{
    /// <summary>
    /// Shared utilities for in-game Escape and Game Over cutscenes (camera switching,
    /// player control teardown, enemy AI/NavMesh lock-free positioning, and legacy Animation playback).
    /// </summary>
    public static class CutsceneUtility
    {
        public static void DisablePlayerForCutscene(GameObject playerObj)
        {
            if (playerObj != null)
            {
                var fps = playerObj.GetComponent<MobileFPS>();
                if (fps != null)
                {
                    fps.AbleToMove = false;
                    fps.isAllowedToMove = false;
                    fps.CamK = false;
                    if (fps.playerCamera2 != null) fps.playerCamera2.enabled = false;
                }

                var look = playerObj.GetComponent<PlayerLook>();
                if (look != null) look.enabled = false;

                var move = playerObj.GetComponent<PlayerMovement>();
                if (move != null) move.enabled = false;

                foreach (var cam in playerObj.GetComponentsInChildren<Camera>(true))
                    cam.enabled = false;

                foreach (var al in playerObj.GetComponentsInChildren<AudioListener>(true))
                    al.enabled = false;
            }

            if (Camera.main != null && (playerObj == null || Camera.main.transform.IsChildOf(playerObj.transform)))
                Camera.main.enabled = false;
        }

        public static void ActivateCutsceneRoot(GameObject root, int cameraDepth = 10)
        {
            if (root == null) return;
            root.SetActive(true);

            var cams = root.GetComponentsInChildren<Camera>(false);
            foreach (var cam in cams)
            {
                if (cam == null) continue;
                cam.enabled = true;
                cam.depth = cameraDepth;
            }

            var anims = root.GetComponentsInChildren<Animation>(false);
            foreach (var anim in anims)
            {
                if (anim != null && anim.playAutomatically && !anim.isPlaying)
                    PlayAnimationClip(anim);
            }
        }

        public static void PlaceCutsceneCharacter(GameObject character, Transform target, string clipName = null)
        {
            if (character == null || target == null) return;
            if (character.transform.parent != null && !character.transform.parent.gameObject.activeSelf)
                character.transform.parent.gameObject.SetActive(true);
            character.SetActive(true);

            var aiGranny = character.GetComponent<AI_Granny>();
            if (aiGranny != null) aiGranny.enabled = false;

            var aiGrandpa = character.GetComponent<AI_Grandpa>();
            if (aiGrandpa != null) aiGrandpa.enabled = false;

            var aiSlendrina = character.GetComponent<AI_Slendrina>();
            if (aiSlendrina != null) aiSlendrina.enabled = false;

            var agent = character.GetComponent<NavMeshAgent>();
            if (agent != null) agent.enabled = false;

            character.transform.position = target.position;
            character.transform.rotation = target.rotation;

            if (!string.IsNullOrEmpty(clipName))
            {
                foreach (var anim in character.GetComponentsInChildren<Animation>(true))
                {
                    if (anim != null && anim.GetClip(clipName) != null)
                    {
                        anim.Play(clipName);
                        break;
                    }
                }
            }
        }

        public static void PlayAnimationClip(Animation anim, string clipName = null)
        {
            if (anim == null) return;

            if (!string.IsNullOrEmpty(clipName) && anim.GetClip(clipName) != null)
            {
                anim.clip = anim.GetClip(clipName);
                anim.Rewind(clipName);
                anim.Play(clipName);
                return;
            }

            if (anim.clip != null)
            {
                anim.Rewind();
                anim.Play();
                return;
            }

            foreach (AnimationState st in anim)
            {
                if (st != null && st.clip != null)
                {
                    anim.clip = st.clip;
                    anim.Rewind(st.name);
                    anim.Play(st.name);
                    return;
                }
            }
        }

        public static Coroutine FadeBlack(MonoBehaviour host, float fromAlpha, float toAlpha, float duration)
        {
            if (host == null) return null;
            return host.StartCoroutine(FadeBlackRoutine(fromAlpha, toAlpha, duration));
        }

        private static IEnumerator FadeBlackRoutine(float fromAlpha, float toAlpha, float duration)
        {
            float elapsed = 0f;
            float dur = Mathf.Max(0.01f, duration);
            while (elapsed < dur)
            {
                elapsed += Time.deltaTime;
                float a = Mathf.Lerp(fromAlpha, toAlpha, Mathf.Clamp01(elapsed / dur));
                GameHUDController.Instance?.SetBlackEndVisible(a > 0.005f, a);
                yield return null;
            }
            GameHUDController.Instance?.SetBlackEndVisible(toAlpha > 0.005f, toAlpha);
        }
    }
}
