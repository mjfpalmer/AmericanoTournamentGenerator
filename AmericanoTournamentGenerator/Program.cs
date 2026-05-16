namespace AmericanoTournamentGenerator
{
  using System.Text.Json;
  using AmericanoTournamentGenerator.Models;

  internal class Program
  {
    static void Main(string[] args)
    {
      int playerCount = 12;
      int roundCount = playerCount - 1;
      int pairsPerRoundCount = playerCount / 2;
      int matchesPerRoundCount = playerCount / 4;
      int allPlayersKey = (1 << playerCount) - 1;

      List<Player> players = GetPlayers(playerCount);
      Console.WriteLine($"Players: {players.Count}");

      List<Pair> possiblePairs = GetPossiblePairs(players);
      Console.WriteLine($"Pairs: {possiblePairs.Count}");

      List<Match> possibleMatches = GetPossibleMatches(possiblePairs);
      Console.WriteLine($"Matches: {possibleMatches.Count}");

      List<Round> possibleRounds = GetPossibleRounds(possiblePairs, pairsPerRoundCount);
      Console.WriteLine($"Rounds: {possibleRounds.Count}");

      List<Tournament> possibleTournaments = GetPossibleTournaments(possibleRounds, roundCount);
      Console.WriteLine($"Tournaments: {possibleTournaments.Count}");

      File.WriteAllText($"Tournament_{playerCount}.json", JsonSerializer.Serialize(possibleTournaments));
    }

    private static List<Player> GetPlayers(int playerCount)
    {
      List<Player> players = [];

      for (int i = 0; i < playerCount; i++)
      {
        players.Add(new Player(i));
      }

      return players;
    }

    private static List<Pair> GetPossiblePairs(List<Player> players)
    {
      List<Pair> possiblePairs = [];

      for (int i1 = 0; i1 < players.Count; i1++)
      {
        for (int i2 = i1 + 1; i2 < players.Count; i2++)
        {
          Player player1 = players[i1];
          Player player2 = players[i2];
          possiblePairs.Add(new Pair(player1, player2));
        }
      }

      return possiblePairs;
    }

    private static List<Match> GetPossibleMatches(List<Pair> possiblePairs)
    {
      List<Match> possibleMatches = [];

      for (int i1 = 0; i1 < possiblePairs.Count; i1++)
      {
        for (int i2 = i1 + 1; i2 < possiblePairs.Count; i2++)
        {
          Pair pair1 = possiblePairs[i1];
          Pair pair2 = possiblePairs[i2];
          if (!pair1.HasSamePlayers(pair2.Key))
          {
            Match match = new Match(pair1, pair2);
            possibleMatches.Add(match);
          }
        }
      }

      return possibleMatches;
    }

    private static List<Round> GetPossibleRounds(List<Pair> possiblePairs, int pairsPerRoundCount)
    {
      List<Round> possibleRounds = [];

      foreach (Pair pair in possiblePairs)
      {
        List<Pair> roundPairs = [pair];
        GetPossibleRounds(
          possibleRounds,
          roundPairs,
          possiblePairs.Where(p => !pair.HasSamePlayers(p.Key)).ToList(),
          pairsPerRoundCount);
      }

      return possibleRounds;
    }

    private static void GetPossibleRounds(List<Round> possibleRounds, List<Pair> roundPairs, List<Pair> remainingPairs, int pairsPerRoundCount)
    {
      foreach (Pair pair in remainingPairs)
      {
        roundPairs = [.. roundPairs, pair];
        if (roundPairs.Count == pairsPerRoundCount)
        {
          Round round = new Round([]);
          for (int i = 0; i < roundPairs.Count; i += 2)
          {
            round.Matches.Add(new Match(roundPairs[i], roundPairs[i + 1]));
          }
          possibleRounds.Add(round);
        }
        else
        {
          GetPossibleRounds(
            possibleRounds,
            roundPairs,
            remainingPairs.Where(p => !pair.HasSamePlayers(p.Key)).ToList(),
            pairsPerRoundCount);
        }
      }
    }

    private static List<Tournament> GetPossibleTournaments(List<Round> possibleRounds, int roundCount)
    {
      List<Tournament> possibleTournaments = [];

      foreach (Round round in possibleRounds)
      {
        List<Round> tournamentRounds = [round];
        GetPossibleTournaments(
          possibleTournaments,
          tournamentRounds,
          possibleRounds.Where(r => !round.HasSamePairs(r)).ToList(),
          roundCount);
      }

      return possibleTournaments;
    }

    private static void GetPossibleTournaments(List<Tournament> possibleTournaments, List<Round> tournamentRounds, List<Round> remainingRounds, int roundCount)
    {
      foreach (Round round in remainingRounds)
      {
        tournamentRounds = [.. tournamentRounds, round];
        if (tournamentRounds.Count == roundCount)
        {
          Tournament tournament = new Tournament(tournamentRounds);
          possibleTournaments.Add(tournament);
        }
        else
        {
          GetPossibleTournaments(
            possibleTournaments,
            tournamentRounds,
            remainingRounds.Where(r => !round.HasSamePairs(r)).ToList(),
            roundCount);
        }
      }
    }

    /*
    Tournament exampleTournamentFor4Players = new Tournament([
      new Round([
        new Match(
          new Pair(players[0], players[1]),
          new Pair(players[2], players[3])
        )
      ]),
      new Round([
        new Match(
          new Pair(players[0], players[2]),
          new Pair(players[1], players[3])
        )
      ]),
      new Round([
        new Match(
          new Pair(players[0], players[3]),
          new Pair(players[1], players[2])
        )
      ])
    ]);
    */
  }
}
