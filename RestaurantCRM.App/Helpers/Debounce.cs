using System;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace RestaurantCRM.AdminApp.Helpers
{
    /// <summary>
    /// Trì hoãn một thao tác (lọc lại danh sách) cho tới khi người dùng ngừng gõ một khoảng ngắn,
    /// tránh dựng lại lưới/thẻ món sau mỗi phím. Mỗi control chủ có một bộ đếm riêng.
    /// Dùng: <c>tb.TextChanged += (s, e) => Debounce.Run(tb, ApplyFilter);</c>
    /// </summary>
    public static class Debounce
    {
        public const int MacDinhMs = 250;

        private sealed class State
        {
            public Timer Timer;
            public Action Action;
        }

        private static readonly ConditionalWeakTable<Control, State> _states = new ConditionalWeakTable<Control, State>();

        public static void Run(Control owner, Action action, int delayMs = MacDinhMs)
        {
            if (action == null) return;
            if (owner == null || owner.IsDisposed) { action(); return; }

            var st = _states.GetValue(owner, o =>
            {
                var s = new State { Timer = new Timer() };
                s.Timer.Tick += (sender, e) =>
                {
                    s.Timer.Stop();
                    if (o.IsDisposed) return;
                    var a = s.Action;
                    s.Action = null;
                    a?.Invoke();
                };
                o.Disposed += (sender, e) => { s.Timer.Stop(); s.Timer.Dispose(); };
                return s;
            });

            st.Action = action;
            st.Timer.Stop();
            st.Timer.Interval = Math.Max(1, delayMs);
            st.Timer.Start();
        }

        /// <summary>Chạy ngay thao tác đang chờ (vd. khi nhấn Enter) thay vì đợi hết thời gian trễ.</summary>
        public static void Flush(Control owner)
        {
            State st;
            if (owner == null || !_states.TryGetValue(owner, out st) || st.Action == null) return;
            st.Timer.Stop();
            var a = st.Action;
            st.Action = null;
            a();
        }
    }
}
