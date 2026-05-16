namespace AmericanoTournamentGenerator.Models
{
  internal class Player(int index)
  {
    public int Index { get; } = index;

    public int Key { get; } = (int)Math.Pow(2, index);
  }
}
