using UnityEngine;

namespace SilentVein.Systems.Sanity
{
    public sealed class SanityController : MonoBehaviour
    {
        public SanityConfig config;
        public int Current { get; private set; }
        public System.Action<int> OnChanged;

        private void Start()
        {
            Current = config != null ? config.maxSanity : 100;
            OnChanged?.Invoke(Current);
        }

        private void Update()
        {
            // passive recovery
            if (config != null && Current < config.maxSanity)
            {
                Gain(config.recoverPerSecond * Time.deltaTime);
            }
        }

        public void Lose(float amount)
        {
            int prev = Current;
            Current = Mathf.Clamp(Mathf.RoundToInt(Current - amount), 0, config.maxSanity);
            if (Current != prev) OnChanged?.Invoke(Current);
        }

        public void Gain(float amount)
        {
            int prev = Current;
            Current = Mathf.Clamp(Mathf.RoundToInt(Current + amount), 0, config.maxSanity);
            if (Current != prev) OnChanged?.Invoke(Current);
        }
    }
}