namespace XPertWebApp.Models;

public class GenericBinding
{
}

public class GenericListResult<Tid, TValue>
{
    public Tid? Id { get; set; }
    public TValue? Value { get; set; }
}
