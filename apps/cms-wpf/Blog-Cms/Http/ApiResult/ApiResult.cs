namespace BlogCms.Http
{
    using System.Diagnostics.CodeAnalysis;

    public class ApiResult
    {
        [MemberNotNullWhen(false, nameof(Error))]
        public virtual bool IsSuccess
        {
            get => Error == null;
        }

        public ApiError? Error { get; }

        protected ApiResult(ApiError? error)
        {
            Error = error;
        }

        public static ApiResult Success()
        {
            return new ApiResult(null);
        }

        public static ApiResult Failure(ApiError error)
        {
            return new ApiResult(error);
        }

        public static implicit operator ApiResult(ApiError error)
        {
            return Failure(error);
        }
    }

    public class ApiResult<T> : ApiResult
    {
        public T? Value { get; }

        [MemberNotNullWhen(true, nameof(Value))]
        public override bool IsSuccess
        {
            get => base.IsSuccess;
        }

        private ApiResult(T? value, ApiError? error) : base(error)
        {
            Value = value;
        }

        public static implicit operator ApiResult<T>(T value)
        {
            return new ApiResult<T>(value, null);
        }

        public static implicit operator ApiResult<T>(ApiError error)
        {
            return new ApiResult<T>(default(T?), error);
        }
    }
}