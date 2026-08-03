using System.Collections.Generic;
using RocksmithToolkitLib.DLCPackage.Manifest;
using RocksmithToolkitLib.DLCPackage.Manifest2014.Tone;
using RocksmithToolkitLib.XML;

namespace RocksmithToolkitLib.DLCPackage.Manifest2014
{
    // Minimal manifest model for Song2014 conversion paths used by RocksmithToTab.
    public class Attributes2014
    {
        public SongArrangementProperties2014 ArrangementProperties { get; set; }
        public int ArrangementSort { get; set; }
        public int ArrangementType { get; set; }
        public string LastConversionDateTime { get; set; }
        public int SongPartition { get; set; }
        public float SongAverageTempo { get; set; }
        public float? SongOffset { get; set; }
        public float SongLength { get; set; }
        public string SongName { get; set; }
        public string SongNameSort { get; set; }
        public string ArtistName { get; set; }
        public string ArtistNameSort { get; set; }
        public string AlbumName { get; set; }
        public string AlbumNameSort { get; set; }
        public int SongYear { get; set; }
        public string AlbumArt { get; set; }
        public float CentOffset { get; set; }
        public decimal CapoFret { get; set; }
        public TuningStrings Tuning { get; set; }
        public string Tone_A { get; set; }
        public string Tone_B { get; set; }
        public string Tone_C { get; set; }
        public string Tone_D { get; set; }
        public string Tone_Base { get; set; }
        public string JapaneseSongName { get; set; }
        public string JapaneseArtistName { get; set; }
        public List<Section> Sections { get; set; }
        public List<ChordTemplate> ChordTemplates { get; set; }
        public List<Phrase> Phrases { get; set; }
        public List<PhraseIteration> PhraseIterations { get; set; }
        public List<Tone2014> Tones { get; set; }
    }
}
