namespace Core.QueryResult;

public record JokeOverview(
    int    id,
    string description,
    string category,
    int    countRate1,
    int    countRate2,
    int    countRate3,
    int    countRate4,
    int    countRate5
);