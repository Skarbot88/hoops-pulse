using System.Text.Json.Serialization;

namespace HoopsPulse.GameWatcher.models;
public record BallDontLieGame
(
    int Id,
    string Data,
    int Period,
    string Status,
    string Time,
    [property: JsonPropertyName("home_team")] BallDontLieTeam HomeTeam,
    [property: JsonPropertyName("visitor_team")] BallDontLieTeam VisitorTeam,
    [property: JsonPropertyName("home_team_score")] int HomeTeamScore,
    [property: JsonPropertyName("visitor_team_score")] int VisitorTeamScore
);
