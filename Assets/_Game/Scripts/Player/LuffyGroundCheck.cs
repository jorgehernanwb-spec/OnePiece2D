using UnityEngine;

namespace Game.Player
{
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class LuffyGroundCheck : MonoBehaviour
    {
        private readonly ContactPoint2D[] contacts = new ContactPoint2D[8];
        private BoxCollider2D bodyCollider;

        private void Awake()
        {
            bodyCollider = GetComponent<BoxCollider2D>();
        }

        public bool HasSupport()
        {
            int count = bodyCollider.GetContacts(contacts);
            for (int i = 0; i < count; i++)
            {
                if (contacts[i].normal.y >= 0.65f)
                    return true;
            }

            return false;
        }
    }
}
