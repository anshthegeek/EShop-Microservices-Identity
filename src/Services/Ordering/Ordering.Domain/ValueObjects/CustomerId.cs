namespace Ordering.Domain.ValueObjects;
 
// this ValueObjects Folder use for reducing the risk of the errors and making more maintainable by defining strong type value object instead of using 'int,Guid,String'.
public record CustomerId
{
    public Guid Value {get;}

    private CustomerId(Guid value) => Value = value;

    public static CustomerId Of(Guid value)
    {
        ArgumentNullException.ThrowIfNull(value);
        if (value == Guid.Empty)
        {
            throw new DomainException("CustomerId cannot be empty.");
        }
    return new CustomerId(value); 
    }
}
   