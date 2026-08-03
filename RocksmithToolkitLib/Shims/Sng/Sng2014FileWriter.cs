using System;

namespace RocksmithToolkitLib.Sng2014HSL
{
    // Minimal implementation used by RocksmithToTab to compute open-string MIDI tuning.
    public static class Sng2014FileWriter
    {
        private static readonly int[] StandardGuitarMidiNotes = { 40, 45, 50, 55, 59, 64 };
        private static readonly int[] StandardBassMidiNotes = { 28, 33, 38, 43, 47, 52 };

        public static int GetMidiNote(short[] tuning, int stringIndex, int fret, bool isBass, int capo)
        {
            var baseNotes = isBass ? StandardBassMidiNotes : StandardGuitarMidiNotes;
            if (stringIndex < 0 || stringIndex >= baseNotes.Length)
                throw new ArgumentOutOfRangeException(nameof(stringIndex));

            int tuningOffset = 0;
            if (tuning != null && stringIndex < tuning.Length)
                tuningOffset = tuning[stringIndex];

            return baseNotes[stringIndex] + tuningOffset + fret + capo;
        }
    }
}
