using Ulgen.Core.Application.Interfaces;

namespace Ulgen.Core.Application.Services
{
    public sealed class StaticAbbreviationProvider : IAbbreviationProvider
    {
        private readonly HashSet<string> _abbreviations;
        public StaticAbbreviationProvider()
        {
            _abbreviations = new(StringComparer.OrdinalIgnoreCase)

            {
                "Dr.", "Prof.", "Doç.", "Yrd.", "Öğr.", "Gör.", "Uzm.", "Asist.", "Av.", "Ecz.", "Mimar.", "Müh.", "Gen.", "Albay.", "Yzb.", "Tğm.", "Sn.", "Hz.",
                "Mah.", "Sok.", "Cad.", "Bulv.", "Apt.", "No.", "İl.", "İlç.", "Bel.", "Köy.", "Yön.", "Kur.", "Bşk.",
                "A.Ş.", "Ltd.", "Şti.", "Tic.", "San.", "A.B.D.", "T.C.", "T.S.K.", "T.H.Y.", "Üniv.", "Fak.",
                "Vb.", "Vd.", "Bkz.", "Bknz.", "Örn.", "Say.", "Cilt.", "Sf.", "Yyl.", "M.Ö.", "M.S.",
                "Mr.", "Mrs.", "Ms.", "Mx.", "Dr.", "Prof.", "Rev.", "Hon.", "St.", "Jr.", "Sr.", "Capt.", "Col.", "Gen.",
                "Inc.", "Corp.", "Ltd.", "Co.", "LLC.", "PLC.", "Assn.", "Gov.", "Dept.", "Univ.", "Inst.",
                "Etc.", "E.g.", "I.e.", "Vs.", "V.", "Approx.", "Min.", "Max.", "Misc.", "Nos.", "Vol.", "Pg.", "Jan.", "Feb.", "Mar.", "Apr.", "Jun.", "Jul.", "Aug.", "Sep.", "Oct.", "Nov.", "Dec."
            };
        }
        public bool IsAbbreviation(ReadOnlySpan<char> word)
        {
            return _abbreviations.GetAlternateLookup<ReadOnlySpan<char>>().Contains(word);
        }
    }
}