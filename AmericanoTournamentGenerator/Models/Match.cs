namespace AmericanoTournamentGenerator.Models
{
  internal class Match(Pair pair1, Pair pair2)
  {
    public Pair Pair1 { get; } = pair1;

    public Pair Pair2 { get; } = pair2;

    public bool HasSamePairs(Match match)
    {
      return this.Pair1.Key == match.Pair1.Key
        || this.Pair1.Key == match.Pair2.Key
        || this.Pair2.Key == match.Pair1.Key
        || this.Pair2.Key == match.Pair2.Key;
    }

    /*
    public bool HasPair(Pair pair)
    {
      return this.Pair1.Key == pair.Key || this.Pair2.Key == pair.Key;
    }
    */
  }
}
