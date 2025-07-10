using Core;
using R3;

namespace Gameplay
{
    public class ArcadeManager : ManagerBase
    {
        public ReactiveProperty<Arcade> ActiveArcade { get; private set; }
            = new ReactiveProperty<Arcade>();

        public override void Startup()
        {

        }

        public void SetActiveArcade(Arcade arcade)
        {
            ActiveArcade.Value = arcade;
        }
    }
}
