using System;

namespace AdventureGame;

public class Lever : IInteractable
{
  private readonly Room _destination;
  private readonly string _direction;

  public string Name { get; }
  public Room Source { get; }
  public bool IsActivated => ReferenceEquals(Source.GetNeighbor(_direction), _destination);

  public Lever(string name, Room source, Room destination, string direction)
  {
    ArgumentNullException.ThrowIfNull(source);
    ArgumentNullException.ThrowIfNull(destination);

    if (direction != Program.NORTH && direction != Program.SOUTH &&
      direction != Program.EAST && direction != Program.WEST)
    {
      throw new ArgumentException("Use a cardinal direction.", nameof(direction));
    }

    if (ReferenceEquals(source, destination))
    {
      throw new InvalidOperationException("A Lever cannot connect a room to itself.");
    }

    Name = name;
    Source = source;
    _destination = destination;
    _direction = direction;
  }

  public bool TryActivate(out string message)
  {
    if (IsActivated)
    {
      message = $"The {Name} has already opened the passage.";
      return false;
    }

    Source.Connect(_direction, _destination);
    message = $"You pull the {Name}. A new passage opens to the {_direction}.";
    return true;
  }

  public string Status => IsActivated ? "activated" : "inactive";

  public bool TryInteract(out string message)
  {
    return TryActivate(out message);
  }
}