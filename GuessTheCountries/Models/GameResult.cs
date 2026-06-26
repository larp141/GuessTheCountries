using System;
using System.Collections.Generic;

namespace GuessTheCountries.Models;

public class GameResult
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime CompletedAt { get; set; }
    public int GuessedCount { get; set; }
    public int TotalCount { get; set; }
    public double SuccessPercent => TotalCount > 0 ? Math.Round((double)GuessedCount / TotalCount * 100, 1) : 0;
    public List<string> GuessedCountries { get; set; } = [];
    public List<string> MissedCountries { get; set; } = [];
    public TimeSpan TimeSpent { get; set; }
}
