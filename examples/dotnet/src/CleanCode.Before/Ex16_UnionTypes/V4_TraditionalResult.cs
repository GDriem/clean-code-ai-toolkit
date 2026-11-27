namespace CleanCode.Before.Ex16_UnionTypes;

// Variant 4: the traditional Result pattern (pre C# 15).
// Much better than the previous three: outcomes are explicit values and no exceptions are used for flow.
// Remaining weaknesses:
//  - errors are stringly typed codes ("DECLINED"...), so a typo compiles;
//  - Value is null on failure; nothing stops you from reading it;
//  - "Pending" is neither success nor failure, so it gets forced into an error code;
//  - nothing forces the caller to handle every code: adding a new one breaks no build.
public class Result<T>
{
    private Result(bool isSuccess, T value, string errorCode, string errorMessage)
    {
        IsSuccess = isSuccess;
        Value = value;
        ErrorCode = errorCode;
        ErrorMessage = errorMessage;
    }

    public bool IsSuccess { get; }
    public T Value { get; }
    public string ErrorCode { get; }
    public string ErrorMessage { get; }

    public static Result<T> Success(T value) => new(true, value, null, null);
    public static Result<T> Failure(string code, string message) => new(false, default, code, message);
}

public class ResultPaymentProcessor
{
    public Result<string> Process(decimal amount) => SimulatedGateway.Decide(amount) switch
    {
        "INVALID" => Result<string>.Failure("INVALID_AMOUNT", "Amount must be positive"),
        "DECLINED" => Result<string>.Failure("DECLINED", SimulatedGateway.InsufficientFunds),
        "PENDING" => Result<string>.Failure("PENDING", "REV-" + SimulatedGateway.Cents(amount)),
        _ => Result<string>.Success("AUTH-" + SimulatedGateway.Cents(amount)),
    };
}

public static class ResultPaymentCaller
{
    public static string Describe(ResultPaymentProcessor processor, decimal amount)
    {
        var result = processor.Process(amount);
        if (result.IsSuccess)
        {
            return "approved:" + result.Value;
        }

        // SMELL: string switch with a default branch; a new error code silently falls into "declined".
        return result.ErrorCode switch
        {
            "INVALID_AMOUNT" => "invalid",
            "PENDING" => "pending:" + result.ErrorMessage,
            _ => "declined:" + result.ErrorMessage,
        };
    }
}
