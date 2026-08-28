using Newtonsoft.Json;
using System.Collections.Generic;

namespace DojoDDD.Api.Helpers
{
    public class Result
    {
        protected Result()
        {
            Messages = new HashSet<string>();
            Kind = ResultKind.Success;
        }

        protected Result(string message, ResultKind kind)
            : this()
        {
            if (!string.IsNullOrWhiteSpace(message))
                Messages.Add(message);

            Kind = kind;
        }

        protected Result(IEnumerable<string> messages, ResultKind kind)
            : this()
        {
            if (messages != null)
                Messages.UnionWith(messages);

            Kind = kind;
        }

        public ISet<string> Messages { get; }

        [JsonIgnore]
        public ResultKind Kind { get; protected set; }

        [JsonIgnore]
        public bool IsFailure => !IsSuccess;

        [JsonIgnore]
        public bool IsSuccess => Messages.Count == 0 && Kind == ResultKind.Success;

        public static Result Ok() => new Result();

        public static Result Fail(string message) => new Result(message, ResultKind.Invalid);

        public static Result Fail(IEnumerable<string> messages) => new Result(messages, ResultKind.Invalid);

        public static Result FailNotFound(string message) => new Result(message, ResultKind.NotFound);

        public static Result FailConflict(string message) => new Result(message, ResultKind.Conflict);
    }

    public class Result<TValue> : Result
    {
        private Result(string message, ResultKind kind)
            : base(message, kind)
        {
        }

        private Result(IEnumerable<string> messages, ResultKind kind)
            : base(messages, kind)
        {
        }

        private Result(TValue value)
        {
            Value = value;
        }

        public TValue Value { get; }

        public static Result<TValue> Ok(TValue value) => new Result<TValue>(value);

        public new static Result<TValue> Fail(string message) => new Result<TValue>(message, ResultKind.Invalid);

        public new static Result<TValue> Fail(IEnumerable<string> messages) => new Result<TValue>(messages, ResultKind.Invalid);

        public new static Result<TValue> FailNotFound(string message) => new Result<TValue>(message, ResultKind.NotFound);

        public new static Result<TValue> FailConflict(string message) => new Result<TValue>(message, ResultKind.Conflict);
    }
}
