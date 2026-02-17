using System;
using project.Visitors;

namespace project.Domain;

// deals some damage
public class ActiveSkill : SkillNode
{
    public int BaseDamage { get; }

    public ActiveSkill(string name, int damage)
        : base(name)
    {
        this.BaseDamage = damage;
    }

    public override void Accept(ISkillTreeVisitor visitor, Player player)
    {
        visitor.Visit(this, player);

        //TODO  Visit  each requirement, and any children nodes and make them accept the visitor
    }
}

//Multiplies the damage of any abilities by a ratio, e.g. 1.5x
public class PassiveSkill : SkillNode
{
    public float DamageMultiplier { get; }

    public PassiveSkill(string name, float multiplier)
        : base(name)
    {
        DamageMultiplier = multiplier;
    }

    public override void Accept(ISkillTreeVisitor visitor, Player player)
    {
        visitor.Visit(this, player);

        //TODO  Visit  each requirement, and any children nodes and make them accept the visitor
    }
}

public class BonusDamageSkill : SkillNode
{
    public int BonusDamage { get; }

    public BonusDamageSkill(string name, int bonusDamage)
        : base(name) { }

    public override void Accept(ISkillTreeVisitor visitor, Player player)
    {
        visitor.Visit(this, player);

        //TODO  Visit  each requirement, and any children nodes and make them accept the visitor
    }
}
