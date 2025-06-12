namespace Infrastructure.Abstactions
{
    public interface IGameService
    {
        void Resume();
        void Pause();
        void Restart();
        void Exit();
    }
}