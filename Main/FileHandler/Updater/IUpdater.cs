using System.Threading.Tasks;

namespace Main.FileHandler.Updater;

public interface IUpdater
{
	Task Update();
}
