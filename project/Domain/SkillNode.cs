using System;
using project.Visitors;

namespace project.Domain;

public abstract class SkillNode
{
    public string Name { get; }
    public List<SkillNode> Children { get; } = new();
    public SkillNode? Parent { get; set; }
    public List<SkillRequirement> Requirements { get; } = new();

    protected SkillNode(string name)
    {
        this.Name = name;
    }

    public void AddChild(SkillNode child)
    {
        if (child.Parent != null && child.Parent != this)
        {
            child.Parent.Children.Remove(child);
        }
        child.Parent = this;
        Children.Add(child);
    }

    //this function should return a  node string recursively in the following format
    // this is a recursive function without a visitor.
    // you can use type checking (eg skill is ActiveSkill) to determine what to print or override the function in the implementation
    // level requirement: L{level number} e.g. L10
    // parent requirement: P
    // child reqruirement: C
    // Active skill: A
    // Passive Skill: P
    // BonusDamageSkill: B

    // every nesting level should use 2 spaces, note the space between the type and the requirements
    /*
        firstletterofnodetype: firstlettersofrequirements
          child (same as parent)
          child (same as parent)
            child(same as parent)
          etc.
        
        example (active needs level 5, with 2 children , one passive thats needs parent, one bonus damage, that needs all childre, with a child who needs level 20)
        A: L5
          P: P
          B: C
            A: L20

        only print the : if the skill has requirements
    */
    public virtual string Print(int level = 0)
    {
        //TODO
        string text = "";
        if (this.Requirements.Count > 0)
        {
            text = ": ";
            PrintRequirements();
        }
        foreach (var child in this.Children)
        {
            text += child.Print(level + 1);
        }
        return text;
    }

    protected string PrintRequirements()
    {
        string text = "";
        int i = 0;
        foreach (var req in this.Requirements)
        {
            text += req.Print();
            if (i < this.Requirements.Count)
            {
                text += " ";
            }
            i++;
        }
        return text;
    }

    public abstract void Accept(ISkillTreeVisitor visitor, Player player);
}
