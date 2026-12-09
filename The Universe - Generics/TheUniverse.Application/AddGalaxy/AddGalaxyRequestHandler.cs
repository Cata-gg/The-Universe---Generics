using RemoteLearning.TheUniverse.Domain;
using RemoteLearning.TheUniverse.Infrastructure;

namespace RemoteLearning.TheUniverse.Application.AddGalaxy
{
    public class AddGalaxyRequestHandler :
        IRequestHandler<AddGalaxyRequest, bool>
    {
        public bool Execute(AddGalaxyRequest request)
        {
            string galaxyName =
                request.GalaxyDetailsProvider.GetGalaxyName();

            return Universe.Instance.AddGalaxy(galaxyName);
        }
    }
}