using Game.Combat;
using UnityEngine;

using Game.Audio;

namespace Game.Items
{
    public sealed class RunPickup : MonoBehaviour
    {
        [SerializeField] private string itemId;
        private PrototypeRun run;
        private bool registered;

        public string ItemId => itemId;

        private void Start()
        {
            if (run == null)
                Register(FindAnyObjectByType<PrototypeRun>(), itemId, dropped: false);
        }

        public void Register(PrototypeRun owner, string id, bool dropped)
        {
            run = owner;
            itemId = id;
            registered = run != null && run.Progress.RegisterItem(id, transform.position, dropped);
            if (!registered)
                Destroy(gameObject);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            var player = other.GetComponentInParent<LuffyDefense>();
            if (registered && player != null && !player.IsDefeated && run.Progress.CollectItem(itemId))
            {
                ShipAudio.Play(ShipCue.Pickup, this);
                Destroy(gameObject);
            }
        }
    }
}
