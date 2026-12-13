using System.Threading;
using Helteix.Tools.Phases;
using UnityEngine;

namespace Project.Gameplay.PauseMenus
{
    public class PausePhase : PhaseCompletionSource<bool>
    {
        protected override Awaitable Initialize(CancellationToken token)
        {
            Time.timeScale = 0;
            return base.Initialize(token);
        }

        protected override Awaitable Dispose(CancellationToken token)
        {
            Time.timeScale = 1;
            return base.Dispose(token);
        }
    }
}