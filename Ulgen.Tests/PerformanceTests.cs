using Ulgen.Core.Application.Services;
using Xunit.Abstractions;
namespace Ulgen.Tests;
public class PerformanceTests
{
    private readonly ITestOutputHelper _output;
    public PerformanceTests(ITestOutputHelper output)
    {
        _output = output;
    }
    [Fact]
    public void FastTokenizer_Logic_Verification()
    {
        // Arrange
        var tokenizer = new FastTokenizer();
        var data = "Baykar, Türkiye merkezli bir makine imalat ve savunma şirketidir. Baykar Makine ismiyle 1986 yılında Özdemir Bayraktar tarafından otomotiv sanayine yerlileştirmeye tabi hassas motor, pompa ve dişli kutusu parçalarının imalatı konusunda hizmet etme amacıyla kurulmuştur. Şirketin adı Bayraktar Kardeşler'in kısaltılmış hâlidir. 2000 yılından itibaren ailenin ikinci nesil mühendislerinin katılımı ile (Haluk ve Selçuk) Baykar bünyesinde savunma ve havacılık dünyasında insansız hava aracı (İHA) teknolojileri ile bu alanda Ar-Ge çalışmalarına başlanılmıştır. Şirket aynı zamanda Teknofest'in paydaşlarından biridir.".AsMemory();

        _output.WriteLine("=== N-GRAM (n=2) ÇIKTILARI ===");

        // Act & Output
        // Sadece 2-gramları (ikili kelimeler) görmek için n=2 veriyoruz
        foreach (var ngram in tokenizer.GetNGrams(data, 2))
        {
            _output.WriteLine($"N-Gram: [{ngram.ToString()}]");
        }
    }
}