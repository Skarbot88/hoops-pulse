using HoopsPulse.Contracts.enums;

namespace HoopsPulse.Contracts;

public record GameEvent
(
    int GameId,
    string HomeTeam,
    string AwayTeam,
    int HomeScore,
    int AwayScore,
    int Quarter,
    string? TimeRemaining,
    DateTime Timestamp,
    EventType EventType
);
