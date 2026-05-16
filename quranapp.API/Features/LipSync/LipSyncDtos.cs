namespace quranapp.API.Features.LipSync;

// ── Rhubarb raw output ─────────────────────────────────────────────────────

public sealed record RhubarbMetadata(string SoundFile, double Duration);
public sealed record RhubarbMouthCue(double Start, double End, string Value);
public sealed record RhubarbOutput(RhubarbMetadata Metadata, List<RhubarbMouthCue> MouthCues);

// ── API response ───────────────────────────────────────────────────────────

public sealed record VisemeFrame(double Start, double End, string Mouth);

public sealed record AnalyzeResponse(
    double Duration,
    int    FrameCount,
    List<VisemeFrame> MouthCues);

public sealed record SaveVisemesRequest(int LetterId, List<VisemeFrame> MouthCues);
public sealed record SaveVisemesResponse(bool Success, string Message);
