using System;
using HdMyHealthMe.Domain.Common;

namespace HdMyHealthMe.Domain.Entities;

public class Patient : BaseAuditableEntity
{
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public DateTime DateOfBirth { get; private set; }
    public string Email { get; private set; } = string.Empty;
    public string PhoneNumber { get; private set; } = string.Empty;

    // Private constructor for EF Core
    private Patient() { }

    public Patient(string firstName, string lastName, DateTime dateOfBirth, string email, string phoneNumber)
    {
        UpdateDetails(firstName, lastName, dateOfBirth, email, phoneNumber);
    }

    public void UpdateDetails(string firstName, string lastName, DateTime dateOfBirth, string email, string phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            throw new ArgumentException("First name cannot be empty.", nameof(firstName));
        
        if (string.IsNullOrWhiteSpace(lastName))
            throw new ArgumentException("Last name cannot be empty.", nameof(lastName));

        // Validate via Email Value Object to ensure correctness
        var _ = ValueObjects.Email.Create(email);

        FirstName = firstName;
        LastName = lastName;
        DateOfBirth = dateOfBirth;
        Email = email;
        PhoneNumber = phoneNumber;
    }
}
