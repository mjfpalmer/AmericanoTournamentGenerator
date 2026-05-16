namespace AmericanoTournamentGenerator.Models
{
  internal class Pair(Player player1, Player player2)
  {
    public Player Player1 { get; } = player1;

    public Player Player2 { get; } = player2;

    public int Key { get; } = player1.Key | player2.Key;

    public bool HasSamePlayers(int pairKey)
    {
      return (this.Key & pairKey) > 0;
    }
  }
}
