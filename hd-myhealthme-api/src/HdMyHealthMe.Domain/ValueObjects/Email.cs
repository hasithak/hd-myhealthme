using System;
using System.Text.RegularExpressions;

namespace HdMyHealthMe.Domain.ValueObjects;

public class Email : IEquatable<Email>
{
    private static readonly Regex EmailRegex = new(
        @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    public string Value { get; }

    private Email(string value)
    {
        Value = value;
    }

    public static Email Create(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentException("Email address cannot be empty.", nameof(email));
        }

        var trimmedEmail = email.Trim();

        if (!EmailRegex.IsMatch(trimmedEmail))
        {
            throw new ArgumentException("Email address is not in a valid format.", nameof(email));
        }

        return new Email(trimmedEmail);
    }

    public override bool Equals(object? obj) => obj is Email other && Equals(other);

    public bool Equals(Email? other) => other is not null && Value.Equals(other.Value, StringComparison.OrdinalIgnoreCase);

    public override int GetHashCode() => Value.ToLowerInvariant().GetHashCode();

    public override string ToString() => Value;

    public static implicit operator string(Email email) => email.Value;

    public static explicit operator Email(string email) => Create(email);
}
