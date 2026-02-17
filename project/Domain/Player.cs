using System;

namespace project.Domain;

// The player
public class Player
{
    public int Level { get; }

    public Player(int level)
    {
        Level = level;
    }
}
