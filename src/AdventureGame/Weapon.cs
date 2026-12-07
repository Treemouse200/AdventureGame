using System;

namespace AdventureGame;

public class Weapon : Item
{
  public Weapon(string name, string description) : base(name, description)
  {
  }

  public override bool TryUse(Player player, string? target, out string message)
  {
    ArgumentNullException.ThrowIfNull(player);

    if (!player.Carries(this))
    {
      message = $"You must carry the {Name} to use it.";
      return false;
    }

    if (string.IsNullOrWhiteSpace(target))
    {
      message = "Specify a Goblin: USE <weapon name> ON <goblin name>.";
      return false;
    }

    Goblin? goblin = player.CurrentRoom.FindGoblin(target);
    if (goblin is not null)
    {
      return goblin.TryDefeat(player, this, out message);
    }

    message = "There is no matching Goblin here. Nothing happens.";
    return false;
  }
}