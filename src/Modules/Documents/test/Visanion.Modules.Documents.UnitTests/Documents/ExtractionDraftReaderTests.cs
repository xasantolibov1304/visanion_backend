namespace Visanion.Modules.Documents.UnitTests.Documents;

using Visanion.Modules.Documents.Application.Documents.Prompts;
using Visanion.Modules.Documents.Domain.Documents;

public class ExtractionDraftReaderTests
{
    [Theory]
    [InlineData("""{"kindMatches":true,"fields":[{"field":"FullName","value":"A"},{"field":"FullName","value":"B"}]}""")]
    [InlineData("""{"kindMatches":true,"fields":[{"field":"Approved","value":"yes"}]}""")]
    [InlineData("""{"fields":[]}""")]
    [InlineData("""[]""")]
    public void Read_RejectsUnusableOutput(string json)
    {
        var draft = ExtractionDraftReader.Read(json);

        Assert.Equal(DocumentErrors.ModelOutputInvalid, draft.Error);
    }

    [Fact]
    public void Read_RejectsAValueOverTheLimit()
    {
        var json = $$"""{"kindMatches":true,"fields":[{"field":"Address","value":"{{new string('a', 501)}}"}]}""";

        Assert.True(ExtractionDraftReader.Read(json).IsFailure);
    }

    [Fact]
    public void Read_AcceptsADocumentOfAnotherKindWithNoFields()
    {
        var draft = ExtractionDraftReader.Read("""{"kindMatches":false,"fields":[]}""");

        Assert.True(draft.IsSuccess);
        Assert.False(draft.Data.KindMatches);
        Assert.Empty(draft.Data.Fields);
    }
}
