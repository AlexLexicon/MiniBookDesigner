namespace MiniBookDesigner;

public class Setup
{
    public static Setup AmericanPaperSize { get; } = new Setup
    {
        FinalWidth = 2.75,
        FinalHeight = 4.25,
        TotalPages = 32,
        LengthsOfThreadCount = 9,
        ThreadInsertOffset = 15,
    };
    public static Setup MiniSize { get; } = new Setup
    {
        FinalWidth = 1,
        FinalHeight = 1.3125,
        TotalPages = 32,
        LengthsOfThreadCount = 9,
        ThreadInsertOffset = 15,
    };

    public required double FinalWidth { get; init; }
    public required double FinalHeight { get; init; }
    public required int TotalPages { get; init; }
    public required int LengthsOfThreadCount { get; init; }
    public required int ThreadInsertOffset { get; init; }
}
