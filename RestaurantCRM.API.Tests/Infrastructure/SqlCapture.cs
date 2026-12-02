using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace RestaurantCRM.API.Tests.Infrastructure;

/// <summary>
/// Ghi lại nguyên văn mọi câu SQL mà EF Core gửi xuống CSDL trong một luồng test (qua DiagnosticListener
/// toàn cục của EF, không cần sửa code ứng dụng). Dùng để chứng minh refactor không đổi câu SQL do EF sinh ra.
/// </summary>
public static class SqlCapture
{
    private static readonly object _lock = new();
    private static List<string>? _current;
    private static IDisposable? _allSub;

    public static void Start()
    {
        lock (_lock)
        {
            _allSub ??= DiagnosticListener.AllListeners.Subscribe(new AllObserver());
            _current = new List<string>();
        }
    }

    public static List<string> Stop()
    {
        lock (_lock)
        {
            var kq = _current ?? new List<string>();
            _current = null;
            return kq;
        }
    }

    private static void Add(string sql)
    {
        lock (_lock) _current?.Add(sql.Replace("\r\n", "\n"));
    }

    private sealed class AllObserver : IObserver<DiagnosticListener>
    {
        public void OnNext(DiagnosticListener listener)
        {
            if (listener.Name == DbLoggerCategory.Name)
                listener.Subscribe(new EfObserver());
        }
        public void OnCompleted() { }
        public void OnError(Exception error) { }
    }

    private sealed class EfObserver : IObserver<KeyValuePair<string, object?>>
    {
        public void OnNext(KeyValuePair<string, object?> e)
        {
            if (e.Key == RelationalEventId.CommandExecuting.Name && e.Value is CommandEventData d)
                Add(d.Command.CommandText);
        }
        public void OnCompleted() { }
        public void OnError(Exception error) { }
    }
}
