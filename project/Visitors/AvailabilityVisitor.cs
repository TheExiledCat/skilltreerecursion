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

    //TODO
    // for all below visits, check if the skill is unlocked or not recursively, also check children
    // use requirement.Accept() to call the recursions into the requirements
    // this code will be the same for all the skills, try to focus on the requirements implementations underneath
    public void Visit(ActiveSkill skill, Player player) { }

    public void Visit(PassiveSkill skill, Player player) { }

    public void Visit(BonusDamageSkill skill, Player player) { }

    public void Visit(AllChildrenUnlockedRequirement requirement, Player player) { }

    public void Visit(ParentUnlockedRequirement requirement, Player player) { }

    public void Visit(LevelRequirement requirement, Player player) { }
}
