using project.Domain;
using project.Visitors;
using Xunit;

namespace tests;

public class SkillTreeTests
{
    const string CombatMastery = "CombatMastery";
    const string Fireball = "Fireball";
    const string Meteor = "Meteor";
    const string Ignite = "Ignite";
    const string Voidling = "Voidling";
    const string Pierce = "Pierce";

    private SkillNode BuildTree()
    {
        Console.WriteLine("Building tree");
        var root = new PassiveSkill(CombatMastery, 1.5f);

        var fireball = new ActiveSkill(Fireball, 50);
        fireball.Requirements.Add(new LevelRequirement(2));

        var meteor = new ActiveSkill(Meteor, 120);
        meteor.Requirements.Add(new AllChildrenUnlockedRequirement(meteor));
        meteor.Requirements.Add(new ParentUnlockedRequirement(meteor));

        var ignite = new BonusDamageSkill(Ignite, 15);
        ignite.Requirements.Add(new LevelRequirement(130));

        var voidling = new ActiveSkill(Voidling, 1000);
        voidling.Requirements.Add(new LevelRequirement(140));

        var pierce = new ActiveSkill(Pierce, 200);
        pierce.Requirements.Add(new ParentUnlockedRequirement(pierce));

        root.AddChild(fireball);
        fireball.AddChild(meteor);
        meteor.AddChild(ignite);
        ignite.AddChild(pierce);
        meteor.AddChild(voidling);
        return root;
    }

    [Fact]
    public void TestBasicLevelRequirement()
    {
        var root = BuildTree();

        AvailabilityVisitor visitor = new AvailabilityVisitor();
        root.Accept(visitor, new Player(1));
        Assert.False(visitor.IsUnlocked(Fireball));

        visitor = new AvailabilityVisitor();
        root.Accept(visitor, new Player(2));
        Assert.True(visitor.IsUnlocked(Fireball));
    }

    [Fact]
    public void TestBasicParentRequirement()
    {
        var fireball = new ActiveSkill(Fireball, 50);
        fireball.Requirements.Add(new LevelRequirement(2));

        var meteor = new ActiveSkill(Meteor, 120);
        meteor.Requirements.Add(new ParentUnlockedRequirement(meteor));

        fireball.AddChild(meteor);

        AvailabilityVisitor visitor = new AvailabilityVisitor();
        fireball.Accept(visitor, new Player(1));
        Assert.False(visitor.IsUnlocked(Meteor));

        visitor = new AvailabilityVisitor();
        fireball.Accept(visitor, new Player(2));
        Assert.True(visitor.IsUnlocked(Meteor));
    }

    [Fact]
    public void TestChildrenRequirements()
    {
        var root = BuildTree();

        AvailabilityVisitor visitor = new AvailabilityVisitor();
        root.Accept(visitor, new Player(130));
        Assert.False(visitor.IsUnlocked(Meteor));

        visitor = new AvailabilityVisitor();
        root.Accept(visitor, new Player(140));
        Assert.True(visitor.IsUnlocked(Meteor));
    }

    //This one is more complicated :)
    [Fact]
    public void TestOverFlowCase()
    {
        var fireball = new ActiveSkill(Fireball, 50);
        fireball.Requirements.Add(new AllChildrenUnlockedRequirement(fireball));
        fireball.Requirements.Add(new LevelRequirement(1));

        var meteor = new ActiveSkill(Meteor, 120);
        meteor.Requirements.Add(new ParentUnlockedRequirement(meteor));

        AvailabilityVisitor visitor = new AvailabilityVisitor();
        fireball.Accept(visitor, new Player(2));
        Assert.True(visitor.IsUnlocked(Meteor));
    }

    [Fact]
    public void TestDamageCalculation()
    {
        var root = BuildTree();
        AvailabilityVisitor availabilityVisitor = new AvailabilityVisitor();
        root.Accept(availabilityVisitor, new Player(1));
        DamageVisitor damageVisitor = new DamageVisitor(availabilityVisitor);
        Assert.Equal(0, damageVisitor.GetDamage(Fireball));

        availabilityVisitor = new AvailabilityVisitor();
        root.Accept(availabilityVisitor, new Player(130));
        damageVisitor = new DamageVisitor(availabilityVisitor);
        Assert.Equal(75, damageVisitor.GetDamage(Fireball));
        Assert.Equal(180, damageVisitor.GetDamage(Meteor));
        Assert.Equal(322, damageVisitor.GetDamage(Pierce));
    }

    [Fact]
    public void TestPrint()
    {
        var root = BuildTree();
        Assert.Equal(
            "P\n  A: L2\n    A: C P\n      B: L130\n        A: P\n      A: L140\n",
            root.Print(0)
        );
    }
}
