using Shouldly;
using Wsdc.Submissions.Services.Validators.Helpers;

namespace Wsdc.Submissions.UnitTests.Validators.Helpers;

/// <summary>
/// Covers the accepted callback designations defined by the submission rules.
/// </summary>
public class CallbackParserTests
{
    [Theory]
    [InlineData("p")]
    [InlineData("P")]
    [InlineData("PROMOTED")]
    [InlineData("y")]
    [InlineData("Y")]
    [InlineData("yes")]
    [InlineData("YES")]
    public void TryParse_PromotedDesignations_AreParsedAsPromoted(string raw)
    {
        CallbackParser.TryParse(raw, out var value).ShouldBeTrue();

        value.Kind.ShouldBe(CallbackKind.Promoted);
        value.AlternateRank.ShouldBeNull();
    }

    [Theory]
    [InlineData("n")]
    [InlineData("N")]
    [InlineData("no")]
    [InlineData("NO")]
    public void TryParse_NotPromotedDesignations_AreParsedAsNotPromoted(string raw)
    {
        CallbackParser.TryParse(raw, out var value).ShouldBeTrue();

        value.Kind.ShouldBe(CallbackKind.NotPromoted);
        value.AlternateRank.ShouldBeNull();
    }

    [Theory]
    [InlineData("A1", 1)]
    [InlineData("A2", 2)]
    [InlineData("A3", 3)]
    public void TryParse_AlternateDesignations_CarryTheirRank(string raw, int expectedRank)
    {
        CallbackParser.TryParse(raw, out var value).ShouldBeTrue();

        value.Kind.ShouldBe(CallbackKind.Alternate);
        value.AlternateRank.ShouldBe(expectedRank);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("A0")]
    [InlineData("A4")]
    [InlineData("a1")]
    [InlineData("Yes")]
    [InlineData("promoted")]
    [InlineData("maybe")]
    [InlineData(" y")]
    [InlineData("y ")]
    public void TryParse_UnacceptedValues_AreRejected(string? raw)
    {
        CallbackParser.TryParse(raw, out _).ShouldBeFalse();
    }
}
