using MagicOnion;

namespace MagicOnionBugDemo.Shared;

public interface IAddService : IService<IAddService>
{
    UnaryResult<int> AddAsync(int? x);
}
