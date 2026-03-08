using System.Collections.Generic;

namespace Ukrainify.GameDetection
{
  public interface IGameDetector
  {
    string Name { get; }
    IReadOnlyList<Game> FindAll();
  }
}
