using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IQTestApp.Utils
{
    public class QuizTimerManager
    {
        private static QuizTimerManager _instance;
        public static QuizTimerManager Instance
        {
            get
            {
                if (_instance == null)
                    _instance = new QuizTimerManager();
                return _instance;
            }
        }

        private Timer _timer;
        public TimeSpan RemainingTime { get; private set; }
        public event Action<TimeSpan> OnTick;
        public event Action OnTimeUp;

        private QuizTimerManager()
        {
            //RemainingTime = TimeSpan.FromMinutes(20);
            SetDuration(20);
            _timer = new Timer();
            _timer.Interval = 1000;
            _timer.Tick += Timer_Tick;
        }

        public void SetDuration(int minutes)
        {
            RemainingTime = TimeSpan.FromMinutes(minutes);
        }

        public void Start()
        {
            _timer.Start();
        }

        public void Stop()
        {
            _timer.Stop();
        }

        public void Reset()
        {
            _timer.Stop();
            OnTick = null;
            OnTimeUp = null;
            SetDuration(20);
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            RemainingTime = RemainingTime.Subtract(TimeSpan.FromSeconds(1));
            if (OnTick != null) OnTick.Invoke(RemainingTime);

            if (RemainingTime.TotalSeconds <= 0)
            {
                _timer.Stop();
                if (OnTimeUp != null) OnTimeUp.Invoke();
            }
        }
    }
}
