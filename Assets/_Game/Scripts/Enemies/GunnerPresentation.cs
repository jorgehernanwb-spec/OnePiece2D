using System.Collections.Generic;
using UnityEngine;

namespace Game.Enemies
{
    [RequireComponent(typeof(Animator), typeof(SpriteRenderer))]
    public sealed class GunnerPresentation : MonoBehaviour
    {
        private readonly Dictionary<string, float> lengths = new();
        private Animator animator;
        private SpriteRenderer sprite;
        private string playing;
        private PirateGunner gunner;

        private void Awake()
        {
            animator = GetComponent<Animator>();
            sprite = GetComponent<SpriteRenderer>();
            gunner = GetComponent<PirateGunner>();
            if (animator.runtimeAnimatorController == null)
                return;

            foreach (var clip in animator.runtimeAnimatorController.animationClips)
                lengths[clip.name] = clip.length;
        }

        public bool CanTelegraph => isActiveAndEnabled && Camera.main != null;

        public bool ShowsOffscreenWarning => TryGetWarning(out _);

        private bool TryGetWarning(out bool left)
        {
            left = false;
            var camera = Camera.main;
            if (gunner == null || !gunner.IsTelegraphing || camera == null)
                return false;

            Vector3 view = camera.WorldToViewportPoint(transform.position);
            left = view.x < 0.5f;
            return view.z <= 0 || view.x < 0 || view.x > 1 || view.y < 0 || view.y > 1;
        }

        private void OnGUI()
        {
            if (!TryGetWarning(out bool left))
                return;

            const float width = 175f;
            const float margin = 16f;
            var area = new Rect(left ? margin : Screen.width - width - margin,
                Screen.height * 0.40f, width, 38f);
            GUI.Box(area, left ? "� Pistolero apuntando" : "Pistolero apuntando �");
        }

        private static readonly int GunBashState = Animator.StringToHash("Base Layer.GunBash");

        public bool HasGunBash => lengths.ContainsKey("GunBash") && animator.HasState(0, GunBashState);

        internal void SampleGunBash(float elapsed, float start, float end, float duration)
        {
            // Sample the authored sprite curve with the same clock as the hitbox.
            float clipTime;
            if (elapsed < start)
                clipTime = 0.25f * Mathf.InverseLerp(0f, start, elapsed);
            else if (elapsed < end)
                clipTime = Mathf.Lerp(0.25f, 0.34f, Mathf.InverseLerp(start, end, elapsed));
            else
                clipTime = Mathf.Lerp(0.34f, 0.99f, Mathf.InverseLerp(end, duration, elapsed));

            playing = "GunBash";
            animator.speed = 0f;
            animator.Play(GunBashState, 0, clipTime / lengths["GunBash"]);
            animator.Update(0f);
        }

        public bool IsProne
        {
            get
            {
                var state = animator.GetCurrentAnimatorStateInfo(0);
                return (state.IsName("Base Layer.Knockdown") && state.normalizedTime >= 0.5f)
                    || (state.IsName("Base Layer.GetUp") && state.normalizedTime < 0.10f / 0.45f);
            }
        }

        public void Play(string clip, float duration, float start = 0f)
        {
            if (playing == clip || !lengths.TryGetValue(clip, out float length))
                return;

            playing = clip;
            animator.speed = duration > 0f ? length / duration : 1f;
            animator.Play(Animator.StringToHash("Base Layer." + clip), 0, start);
        }

        public void Face(int facing) => sprite.flipX = facing < 0;

        public void Fade(float opacity)
        {
            var color = sprite.color;
            color.a = opacity;
            sprite.color = color;
        }

        public void Flash(Vector2 position, Sprite flashSprite)
        {
            var flash = new GameObject("Gunner Muzzle Flash");
            flash.transform.position = position;
            var renderer = flash.AddComponent<SpriteRenderer>();
            renderer.sprite = flashSprite;
            renderer.drawMode = SpriteDrawMode.Sliced;
            renderer.size = new Vector2(0.34f, 0.18f);
            renderer.color = new Color(1f, 0.73f, 0.2f);
            renderer.sortingOrder = 3;
            Destroy(flash, 0.06f);
        }
    }
}
