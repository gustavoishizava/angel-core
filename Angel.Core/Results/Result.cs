using Angel.Core.ExtensionMethods;
using Angel.Core.Results.Abstractions;

namespace Angel.Core.Results;

public class Result(IDictionary<string, string[]> errors) : IResult
{
    public bool Successfully => Errors.IsNullOrEmpty();
    public IDictionary<string, string[]> Errors { get; private set; } = errors;

    public static Result Success() => new(new Dictionary<string, string[]>());

    public static Result Failure(IDictionary<string, string[]> errors) => new(errors);

    public static Result Failure(string error, string detail) => Failure(
        new Dictionary<string, string[]>
        {
            { error, [detail] }
        });
}

public sealed class Result<TData>(TData? value,
    IDictionary<string, string[]> errors) 
    : Result(errors), IResult<TData> where TData : class
{
    public TData? Value { get; private set; } = value;

    public static Result<TData> Success(TData value) => new(value, new Dictionary<string, string[]>());

    public new static Result<TData> Failure(IDictionary<string, string[]> errors) => new(null, errors);

    public static Result<TData> Failure(TData data, IDictionary<string, string[]> errors) => new(data, errors);

    public static new Result<TData> Failure(string error, string detail) => Failure(
        new Dictionary<string, string[]>
        {
            { error, [detail] }
        });
}