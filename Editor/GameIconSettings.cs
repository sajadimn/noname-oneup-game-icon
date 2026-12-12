[System.Flags]
public enum GameIconSettings
{
    Default = 1,
    Legacy = 2,
    Round = 4,
    Adaptive = 8,
    iOS = 16,
    All = Default | Legacy | Round | Adaptive | iOS
}
