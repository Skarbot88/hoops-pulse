using HoopsPulse.Contracts.enums;

namespace HoopsPulse.Contracts;

public record Moment
(
    int GameId,
    string Description,
    DateTime Timestamp,
    MomentType MomentType
);