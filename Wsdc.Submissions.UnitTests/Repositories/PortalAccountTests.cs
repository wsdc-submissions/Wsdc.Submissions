using Shouldly;
using Wsdc.Submissions.Core;
using Wsdc.Submissions.Repositories;

namespace Wsdc.Submissions.UnitTests.Repositories;

/// <summary>
/// The portal hashes keys with PHP bcrypt ($2y$) and lowercase hex SHA-256.
/// These vectors were produced by PHP password_hash and hash('sha256') for the same plaintext.
/// </summary>
public class PortalAccountTests
{
    private const string PhpTestKey = "wsk_testvector_do_not_use_0001";
    private const string PhpSha256 = "d6a0ca828eb89458b06cd0eae274a697f9d21baf4b284261886e53ce427b6d27";
    private const string PhpBcrypt = "$2y$10$I.p0TYgOZRB1sjKu/yyUmeXbU.zGIHmFIjiFXJb925GRaOmTaMOlO";

    [Fact]
    public void PhpBcryptHash_VerifiesWithBcryptNet()
    {
        BCrypt.Net.BCrypt.Verify(PhpTestKey, PhpBcrypt).ShouldBeTrue();
    }

    [Fact]
    public void PhpSha256_MatchesHashUtility()
    {
        HashUtility.ComputeSha256Hash(PhpTestKey).ShouldBe(PhpSha256);
    }

    [Theory]
    [InlineData("Admin, SubmissionsApi", true)]
    [InlineData("SubmissionsApi", true)]
    [InlineData(" SubmissionsApi ", true)]
    [InlineData("Admin,SubmissionsApi,ScoringManager", true)]
    [InlineData("SubmissionsApix", false)]
    [InlineData("Admin", false)]
    [InlineData("submissionsapi", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void SubmissionsApiRole_MatchesWholeTokensOnly(string? roles, bool expected)
    {
        PortalRoles.HasSubmissionsApiRole(roles).ShouldBe(expected);
    }
}
