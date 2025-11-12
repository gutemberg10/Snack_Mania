using Snack_Mania.Models;

namespace Snack_Mania.Repositories.Interfaces
{
    public interface ILancheRepository
    {
        IEnumerable<Lanche> Lanches { get; }
        IEnumerable<Lanche> lanchesPreferidos { get; }
        Lanche GetLancheById(int lancheId);
    }
}
