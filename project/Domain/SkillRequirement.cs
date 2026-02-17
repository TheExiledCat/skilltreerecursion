using System;
using project.Visitors;

namespace project.Domain;

public abstract class SkillRequirement
{
    public abstract void Accept(ISkillTreeVisitor visitor, Player player);
    public abstract string Print();
}
