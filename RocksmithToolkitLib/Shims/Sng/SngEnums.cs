namespace RocksmithToolkitLib.Sng
{
    public enum ArrangementName
    {
        Lead = 0,
        Rhythm,
        Combo,
        Bass,
        Vocals,
        JVocals,
        ShowLights
    }

    public enum ArrangementType
    {
        Guitar,
        Bass,
        Vocal,
        ShowLight,
        Unknown
    }

    public enum PluckedType
    {
        NotPicked = 0,
        Picked = 1
    }

    public enum Metronome
    {
        None,
        Itself,
        Generate
    }
}
