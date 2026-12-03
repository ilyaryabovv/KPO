using FitnessCenter.Api.Infrastructure;

namespace FitnessCenter.Api.Tests;

public class PasswordHashTests
{
    [Fact]
    public void Verify_accepts_the_password_that_was_hashed()
    {
        var stored = PasswordHash.Hash("demo123");

        Assert.True(PasswordHash.Verify("demo123", stored));
    }

    [Fact]
    public void Verify_rejects_a_different_password()
    {
        var stored = PasswordHash.Hash("demo123");

        Assert.False(PasswordHash.Verify("other-password", stored));
    }

    [Fact]
    public void Verify_rejects_a_stored_value_without_a_salt()
    {
        Assert.False(PasswordHash.Verify("demo123", "not-a-hash"));
    }
}
