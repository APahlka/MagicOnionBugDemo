using MagicOnion;
using MagicOnion.Server;
using MagicOnionBugDemo.Shared;

namespace MagicOnionBugDemo.Server;

public class AddService : ServiceBase<IAddService>, IAddService
{
    public async UnaryResult<int> AddAsync(int? x)
    {
        var add = x ?? 0;
        return 10 + add;
    }
}
