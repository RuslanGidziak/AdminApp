namespace AdminApp.BLL;

// Порушене бізнес-правило: помилка, яку користувач може виправити
public class BusinessRuleException : Exception
{
    public IReadOnlyList<string> Errors { get; }

    public BusinessRuleException(string error) : this(new[] { error })
    {
    }

    public BusinessRuleException(IEnumerable<string> errors) : base(string.Join(" ", errors))
    {
        Errors = errors.ToList();
    }
}
