using Core.Domain.Errors.Account;
using Core.Domain.Exceptions;

namespace Core.Domain.ValueObjects;

public class Nickname : ValueObjectBase
{
    // EF Core constructor
    private Nickname()
    {
        Value = null!;
    }
    private Nickname(string value)
    {
        Value = value;
    }
    
    public string Value { get; }
    
    public static Nickname Create(string nickname)
    {
        if (string.IsNullOrWhiteSpace(nickname))
            throw new DomainException(AccountErrors.InvalidNickname);
        return new Nickname(nickname);
    }
    
    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }
    
    public static implicit operator string(Nickname nickname) => nickname.Value;
    public static explicit operator Nickname(string value) => Create(value); 
}