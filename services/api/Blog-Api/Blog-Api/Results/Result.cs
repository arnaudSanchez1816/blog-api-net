namespace BlogApi.Results
{
    using System.Diagnostics.CodeAnalysis;

    public class Result
    {
        public IReadOnlyList<Error> Errors { get; }
        public virtual bool IsSuccess => Errors.Count == 0;

        protected Result(IReadOnlyList<Error> errors)
        {
            Errors = errors;
        }

        public static Result Success()
        {
            return new Result([]);
        }

        public static Result Failure(params Error[] errors)
        {
            return new Result(errors);
        }

        public static Result Failure(IEnumerable<Error> errors)
        {
            return new Result(errors.ToList());
        }

        public static implicit operator Result(Error error)
        {
            return new Result([error]);
        }
    }

    public sealed class Result<T> : Result
    {
        public T? Value { get; }

        [MemberNotNullWhen(true, nameof(Value))]
        public override bool IsSuccess
        {
            get => base.IsSuccess;
        }

        private Result(T value) : base([])
        {
            Value = value;
        }

        private Result(IReadOnlyList<Error> errors) : base(errors)
        {
        }

        public static Result<T> Success(T value)
        {
            return new Result<T>(value);
        }

        public new static Result<T> Failure(params Error[] errors)
        {
            return new Result<T>(errors);
        }

        public static implicit operator Result<T>(T value)
        {
            return Success(value);
        }

        public static implicit operator Result<T>(Error error)
        {
            return Failure(error);
        }
    }
}