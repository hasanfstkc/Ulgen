using System.Net;
using System.Net.WebSockets;
using System.Text;
using System.Text.RegularExpressions;
using Ulgen.Core.Application.Interfaces;
using Ulgen.Core.Application.Services;
namespace Ulgen.Core.Application.Pipelines.Ingestion.Orchestrators
{
    public class SemanticOrchestrator
    {
        private readonly IIngestionRulesProvider _rulesProvider;
        private readonly IRawLogService _rawLogService;
        private readonly ITokenizer _tokenizer;
        private readonly ITextSegmenter _textSegmenter;
        private static readonly Regex WikiInternalGarbage = new Regex(
        @"(?s)\{\{.*?\}\}|\[\[(?:Dosya|File|Kategori|Category):.*?\]\]|<ref.*?>.*?</ref>|<.*?>",
        RegexOptions.Compiled);

        private static readonly Regex LinkCleaner = new Regex(
            @"\[\[(?:[^|\]]*\|)?([^\]]+)\]\]",
            RegexOptions.Compiled);
        public SemanticOrchestrator(IIngestionRulesProvider rulesProvider, IRawLogService rawLogService, ITokenizer tokenizer, ITextSegmenter textSegmenter)
        {
            _rulesProvider = rulesProvider;
            _rawLogService = rawLogService;
            _tokenizer = tokenizer;
            _textSegmenter = textSegmenter;
        }
        public async Task RunAsync(CancellationToken ct)
        {
            var rules = await _rulesProvider.GetAsync(ct);
            var rawLogs = _rawLogService.GetAll(false);
            var hashService = new ContentHashService();
            foreach (var rawLog in rawLogs)
            {
                var rawText = Clean(Encoding.UTF8.GetString(rawLog.RawPayload));
                var hashContext = hashService.ComputeSha256Hex(rawText, rules.Hashing.HashSaltEnvVar);
                var segments = _textSegmenter.GetSentences(rawText.AsMemory());
                foreach (var item in segments)
                {
                    var nGrams = _tokenizer.GetNGrams(item);
                    foreach (var nGram in nGrams)
                    {
                        var test = nGram.ToString();
                    }
                }

            }

        }
        public static string Clean(string rawXmlText)
        {
            if (string.IsNullOrWhiteSpace(rawXmlText)) return string.Empty;
            string decoded = WebUtility.HtmlDecode(rawXmlText);
            string noTemplates = WikiInternalGarbage.Replace(decoded, string.Empty);
            string cleanText = LinkCleaner.Replace(noTemplates, "$1");
            return NormalizeWhitespace(cleanText);
        }

        private static string NormalizeWhitespace(string input)
        {
            var sb = new StringBuilder();
            bool lastWasSpace = false;
            foreach (char c in input)
            {
                if (char.IsWhiteSpace(c))
                {
                    if (!lastWasSpace)
                    {
                        sb.Append(' ');
                        lastWasSpace = true;
                    }
                }
                else
                {
                    sb.Append(c);
                    lastWasSpace = false;
                }
            }
            return sb.ToString().Trim();
        }
    }
}