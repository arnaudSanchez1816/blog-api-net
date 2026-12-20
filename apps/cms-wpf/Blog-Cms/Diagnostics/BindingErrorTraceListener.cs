namespace BlogCms.Diagnostics
{
    using System.Diagnostics;
    using System.Text;
    using Microsoft.Extensions.Logging;

    public class BindingErrorTraceListener : TraceListener
    {
        private readonly ILogger<BindingErrorTraceListener> _logger;
        private readonly StringBuilder _buffer = new StringBuilder();

        public BindingErrorTraceListener(ILogger<BindingErrorTraceListener> logger)
        {
            _logger = logger;
        }

        public override void Write(string? message)
        {
            _buffer.Append(message);
        }

        public override void WriteLine(string? message)
        {
            _buffer.Append(message);
            _logger.LogError("WPF binding error: {message}", _buffer.ToString());
            _buffer.Clear();
        }
    }
}