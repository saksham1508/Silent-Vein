using UnityEngine;

namespace SilentVein.Systems.Fractures
{
    // Handles fracture start/stop and outcome effects
    public sealed class FractureManager : MonoBehaviour
    {
        public MemoryFractureEvent data;
        private float timer;
        private bool running;

        public System.Action<FractureOutcome> OnResolved;

        public void Begin()
        {
            if (data == null) { Debug.LogWarning("Fracture data missing"); return; }
            running = true;
            timer = data.timeLimitSeconds;
            // TODO: switch to first-person camera, apply postFX
        }

        private void Update()
        {
            if (!running) return;
            timer -= Time.deltaTime;
            if (timer <= 0f)
            {
                Resolve(FractureOutcome.Timeout);
            }
        }

        public void Resolve(FractureOutcome outcome)
        {
            running = false;
            // TODO: sanity effects, spawn enemies on fail
            OnResolved?.Invoke(outcome);
            // TODO: switch camera back, restore profiles
        }
    }
}