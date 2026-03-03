namespace ShoppingCart.Services;

/// <summary>
/// Logging service.
/// 
/// ⚠️ NOTE: This is a concrete class without an interface!
/// Your task is to create an ILogger interface.
/// </summary>
public class LoggingService
{
    private readonly List<string> _logs = new();
    
    /// <summary>
    /// Writes a message to the log.
    /// </summary>
    public void Log(string message)
    {
        var logEntry = $"[{DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}] INFO: {message}";
        _logs.Add(logEntry);
        Console.WriteLine(logEntry);
    }
    
    /// <summary>
    /// Writes an error to the log.
    /// </summary>
    public void LogError(string message, Exception? ex = null)
    {
        var logEntry = $"[{DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}] ERROR: {message}";
        if (ex != null)
        {
            logEntry += $" | Exception: {ex.Message}";
        }
        _logs.Add(logEntry);
        Console.WriteLine(logEntry);
    }
    
    /// <summary>
    /// Returns all log entries.
    /// </summary>
    public List<string> GetLogs() => _logs.ToList();
}
