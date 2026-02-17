using System;
using project.Domain;

namespace project.Visitors;

//this class calculates the damage of any active skill based on any modifiers and passsives, in the order those modifiers appeared in the tree
// this visitor is used after availability has already been computed
// recommend storing and updating the calculated damage values in a dictionary while passing
// modifiers go from the top of the tree downwards and left to right for siblings
// if a parent multiplies  by 2x, its children will be baseDamage x2
// flat damage bonusses are calculated first, followed by ratios
// damage modifiers and bonusses are additive, a modifier of 1.5x followed by a 1.6x = 3.1x
public class DamageVisitor : ISkillTreeVisitor
{
    public AvailabilityVisitor AvailabilityVisitor { get; }

    public DamageVisitor(AvailabilityVisitor availabilityVisitor)
    {
        AvailabilityVisitor = availabilityVisitor;
    }

    //calculates the damage of an active skill based on all the modifiers above it
    // round down to nearest int for float accuracy
    // 0 if skill is locked
    public int GetDamage(string skillName)
    {
        //TODO
        return 0;
    }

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

    //requirements dont apply here, leave empty
    public void Visit(AllChildrenUnlockedRequirement requirement, Player player) { }

    public void Visit(ParentUnlockedRequirement requirement, Player player) { }

    public void Visit(LevelRequirement requirement, Player player) { }
}
