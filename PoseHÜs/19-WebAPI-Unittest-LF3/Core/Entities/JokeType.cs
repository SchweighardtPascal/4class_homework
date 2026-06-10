namespace Core.Entities;

public enum JokeType
{
    Standard, // A regular joke with no special features.
    Locked,   // A joke that is locked and cannot be accessed without proper authorization.
    AdultOnly // A joke that is intended for adult audiences and may contain mature content.
}