using System;
using project.Domain;

namespace project.Visitors;

// this class computes wether or not skills are unlocked. Dictionary recommended
public class AvailabilityVisitor : ISkillTreeVisitor
{
    //this function must return wether or not a skill is unlocked AFTER the tree has been visited
    public bool IsUnlocked(string skillName)
    {
        //TODO
        return false;
    }

    // for all below visits, check if the skill is unlocked or not recursively
    public void Visit(ActiveSkill skill, Player player)
    {
        //TODO
    }

    public void Visit(PassiveSkill skill, Player players)
    {
        //TODO
    }

    public void Visit(BonusDamageSkill skill, Player player)
    {
        //TODO
    }

    public void Visit(AllChildrenUnlockedRequirement requirement, Player player)
    {
        //TODO
    }

    public void Visit(ParentUnlockedRequirement requirement, Player player)
    {
        //TODO
    }

    public void Visit(LevelRequirement requirement, Player player)
    {
        //TODO
    }
}
