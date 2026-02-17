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

    public abstract void Accept(ISkillTreeVisitor visitor, Player player);
}
