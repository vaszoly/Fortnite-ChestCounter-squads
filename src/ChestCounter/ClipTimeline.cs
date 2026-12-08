namespace ChestCounter;

/// <summary>One chest of the selected match, as shown on the replay timeline strip and in the Clips tab list.</summary>
public sealed record ClipTick(float Time, string Kind, bool Destroyed, bool Recorded);

/// <summary>
/// What the replay timeline strip draws: the part of the replay the game's timeline covers (start/end, in replay
/// seconds) and the chests to mark.
/// </summary>
public sealed record ClipTimelineView(double Start, double End, IReadOnlyList<ClipTick> Ticks)
{
    public static readonly ClipTimelineView Empty = new(0, 1, Array.Empty<ClipTick>());

    /// <summary>0 at the start of the game's timeline, 1 at its end. The caller clamps to the strip's width.</summary>
    public double Position(ClipTick tick) => End > Start ? (tick.Time - Start) / (End - Start) : 0;
}

/// <summary>
/// The replay timeline strip of the Clips tab: chest moments placed on the game's replay timeline.
/// The chest times come straight from the saved match (no replay parsing here), so old matches work too.
/// </summary>
public static class ClipTimeline
{
    /// <summary>Length of the game's timeline in replay seconds (the match's duration, or a fallback).</summary>
    public static double Duration(MatchRecord m)
    {
        if (m.DurationSeconds is int d && d > 0)
        {
            return d;
        }

        var last = m.Chests.Count > 0 ? m.Chests.Max(c => c.TimeSeconds) : 0;
        return Math.Max(60, last + 60);
    }

    /// <summary>The match selected in the Clips tab, or the most recent one when none was chosen.</summary>
    public static MatchRecord? Selected(IEnumerable<MatchRecord> matches, string? sessionId)
    {
        var list = matches as IList<MatchRecord> ?? matches.ToList();
        if (!string.IsNullOrEmpty(sessionId) && list.FirstOrDefault(m => m.SessionId == sessionId) is { } selected)
        {
            return selected;
        }
        return list.OrderByDescending(m => m.MatchStartUtc ?? m.AnalyzedAtUtc).FirstOrDefault();
    }

    /// <summary>The strip model of a match, with its own timeline offset (0 normally).</summary>
    public static ClipTimelineView View(MatchRecord m)
    {
        var end = Duration(m);
        var start = double.IsFinite(m.ClipOffsetSeconds) ? Math.Clamp(m.ClipOffsetSeconds, 0, Math.Max(0, end - 1)) : 0;
        return new ClipTimelineView(start, end, Ticks(m));
    }

    public static IReadOnlyList<ClipTick> Ticks(MatchRecord m) =>
        m.Chests.Select(c => new ClipTick(c.TimeSeconds, c.Kind, c.Destroyed, c.Recorded)).ToList();

    /// <summary>"1:44.2" (minutes:seconds.tenths, the scale of the replay timeline).</summary>
    public static string TimeText(double seconds)
    {
        if (!double.IsFinite(seconds) || seconds < 0)
        {
            seconds = 0;
        }
        var whole = (int)Math.Floor(seconds);
        var tenths = (int)Math.Round((seconds - whole) * 10);
        if (tenths == 10)
        {
            whole++;
            tenths = 0;
        }
        return $"{whole / 60}:{whole % 60:00}.{tenths}";
    }

    /// <summary>CSS class of the little colored dot in front of a chest kind (Clips tab).</summary>
    public static string KindClass(string kind, bool destroyed) => destroyed ? "k-broken" : ChestKinds.Canonical(kind) switch
    {
        ChestKinds.Rare => "k-rare",
        ChestKinds.Buried => "k-buried",
        ChestKinds.Extraction or ChestKinds.PosterChest => "k-relic",
        _ => "k-normal",
    };
}
