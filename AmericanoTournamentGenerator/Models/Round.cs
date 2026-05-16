namespace AmericanoTournamentGenerator.Models
{
  using System.Collections.Generic;

  internal class Round(List<Match> matches)
  {
    public List<Match> Matches { get; } = matches;

    public bool HasSamePairs(Round round)
    {
      return this.Matches.Any(match1 => round.Matches.Any(match2 => match1.HasSamePairs(match2)));
    }

    /*
    public bool HasMatchWithPair(Pair pair)
    {
      return this.Matches.Any(match => match.HasPair(pair));
    }
    */
  }
}
