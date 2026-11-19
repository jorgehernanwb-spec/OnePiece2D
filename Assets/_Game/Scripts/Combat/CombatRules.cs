namespace Game.Combat
{
    public static class CombatRules
    {
        // A null team denotes an independent environmental hazard.
        public static bool CanAffect(CombatTeam? team, DamageReceiver source, DamageReceiver target)
        {
            return target != null && target != source && target.CanReceiveDamage
                && (!team.HasValue || target.Team != team.Value);
        }
    }
}
