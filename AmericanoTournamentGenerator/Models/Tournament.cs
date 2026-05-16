namespace AmericanoTournamentGenerator.Models
{
  using System.Collections.Generic;

  internal class Tournament(List<Round> rounds)
  {
    public List<Round> Rounds { get; } = rounds;

    public List<Match> Matches => this.Rounds.SelectMany(r => r.Matches).ToList();

    /*
    public bool HasMatchWithPair(Pair pair)
    {
      return this.Rounds.Any(round => round.HasMatchWithPair(pair));
    }
    */
  }
}
