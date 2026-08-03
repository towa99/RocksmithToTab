using System.Collections.Generic;

namespace RocksmithToolkitLib.DLCPackage.Manifest
{
    public class ChordTemplate
    {
        public int ChordId { get; set; }
        public string ChordName { get; set; }
        public List<int> Fingers { get; set; }
        public List<int> Frets { get; set; }
    }

    public class Phrase
    {
        public int MaxDifficulty { get; set; }
        public string Name { get; set; }
        public int IterationCount { get; set; }
    }

    public class PhraseIteration
    {
        public int PhraseIndex { get; set; }
        public int MaxDifficulty { get; set; }
        public string Name { get; set; }
        public float StartTime { get; set; }
        public float EndTime { get; set; }
        public List<float> MaxScorePerDifficulty { get; set; }
    }

    public class Section
    {
        public string Name { get; set; }
        public string UIName { get; set; }
        public int Number { get; set; }
        public float StartTime { get; set; }
        public float EndTime { get; set; }
        public int StartPhraseIterationIndex { get; set; }
        public int EndPhraseIterationIndex { get; set; }
        public bool IsSolo { get; set; }
    }
}
