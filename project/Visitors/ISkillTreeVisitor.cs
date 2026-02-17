using System;
using project.Domain;

namespace project.Visitors;

public interface ISkillTreeVisitor
{
    // Skill visits
    void Visit(ActiveSkill skill, Player player);
    void Visit(PassiveSkill skill, Player player);
    void Visit(BonusDamageSkill skill, Player player);

    // Requirement visits
    void Visit(AllChildrenUnlockedRequirement requirement, Player player);
    void Visit(ParentUnlockedRequirement requirement, Player player);
    void Visit(LevelRequirement requirement, Player player);
}
