using RoR2;
using RoR2.Skills;

namespace SeamstressVariant.Survivors.SeamstressVariant
{
    public class HealingHeartSkillDef : SkillDef
    {
        private static bool HasMissingHealth(GenericSkill skillSlot)
        {
            HealthComponent healthComponent = skillSlot.characterBody?.healthComponent;
            return healthComponent != null && healthComponent.missingHealth > 0f;
        }

        public override bool CanExecute(GenericSkill skillSlot)
        {
            return base.CanExecute(skillSlot) && HasMissingHealth(skillSlot);
        }

        public override bool IsReady(GenericSkill skillSlot)
        {
            return base.IsReady(skillSlot) && HasMissingHealth(skillSlot);
        }
    }
}