using Helteix.Tools.Phases;

namespace Project.Core.Contract
{
    public class WaitAcceptContract : PhaseCompletionSource<bool>
    {
        public float timeToAccept;

        public WaitAcceptContract(float timeToAccept)
        {
            this.timeToAccept = timeToAccept;
        }
    }
}