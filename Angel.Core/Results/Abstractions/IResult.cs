namespace Angel.Core.Results.Abstractions;

public interface IResult
{
    bool Successfully { get; }
    IDictionary<string, string[]> Errors { get; }
}

public interface IResult<out TData> : IResult
{
    TData? Value { get; }
}