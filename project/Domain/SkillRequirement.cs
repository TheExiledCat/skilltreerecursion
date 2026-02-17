using System;
using project.Visitors;

namespace project.Domain;

public abstract class SkillRequirement
{
    public abstract void Accept(ISkillTreeVisitor visitor, Player player);

    //TODO see SkillNode.Print for this to make sense
    public abstract string Print();
}
