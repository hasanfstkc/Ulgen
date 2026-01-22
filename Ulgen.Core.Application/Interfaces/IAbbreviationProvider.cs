namespace Ulgen.Core.Application.Interfaces
{
    public interface IAbbreviationProvider
    {
        bool IsAbbreviation(ReadOnlySpan<char> word);
    }
}