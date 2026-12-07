using Game.Player;
using UnityEngine;

namespace Game.Enemies
{
    public sealed class AlvidaFinisherFunding : MonoBehaviour, ISpecialFinisherFunding
    {
        [SerializeField] private AlvidaBoss boss;

        public bool IsAvailable => this != null && isActiveAndEnabled && boss != null && boss.isActiveAndEnabled
            && boss.State == AlvidaBossState.Vulnerable;
    }
}
