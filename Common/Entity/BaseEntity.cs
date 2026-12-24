namespace Common.Entity;
public class BaseEntity
{
    public long Id { get; set; }
    public DateTimeOffset ModifiedAt { get; protected set; }
}
