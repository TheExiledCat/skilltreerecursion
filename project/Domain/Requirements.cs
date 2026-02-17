using System;
using project.Visitors;

namespace project.Domain;

// The player must be atleast this level to fulfill the requirement
public class LevelRequirement : SkillRequirement
{
    public int LevelRequired { get; }

    public LevelRequirement(int level)
    {
        LevelRequired = level;
    }

    public override void Accept(ISkillTreeVisitor visitor, Player player)
    {
        visitor.Visit(this, player);
    }

    public override string Print()
    {
        //TODO
        return "";
    }
}

// the skills parent skill must be unlocked first
public class ParentUnlockedRequirement : SkillRequirement
{
    public SkillNode Skill { get; }

    public ParentUnlockedRequirement(SkillNode node)
    {
        Skill = node;
    }

    public override void Accept(ISkillTreeVisitor visitor, Player player)
    {
        visitor.Visit(this, player);
    }

    public override string Print()
    {
        //TODO

        return "";
    }
}

//All children of this node must be unlocked before this will unlock
// For testing purposes no circular dependencies will exist to cause stack overflows
public class AllChildrenUnlockedRequirement : SkillRequirement
{
    public SkillNode Skill { get; }

    public AllChildrenUnlockedRequirement(SkillNode skill)
    {
        Skill = skill;
    }

    public override void Accept(ISkillTreeVisitor visitor, Player player)
    {
        visitor.Visit(this, player);
    }

    public override string Print()
    {
        //TODO

        return "";
    }
}
