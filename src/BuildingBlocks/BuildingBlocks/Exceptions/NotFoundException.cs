
namespace BuildingBlocks.Exceptions;
public class NotFoundException : Exception
{
    public NotFoundException(String message) : base(message)
    {
    }

    public NotFoundException(string name, object key) : base($"Entity \"{name}\" ({key}) was not found.")
    {
    }

}