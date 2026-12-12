#nullable enable

using System;
using System.Collections.Generic;
using System.IO;

namespace FrontierDispatch.Core
{
    /// <summary>
    /// Straightforward queries over the supplied WorldData.
    ///
    /// The starter project intentionally performs these queries directly over the stored
    /// collections. The implementation is correct, but students should analyze
    /// how its work scales as the world becomes larger and queries are repeated.
    ///
    /// Do not assume that every method must be replaced. Identify the operations
    /// that matter first, then justify any representation changes.
    /// </summary>
    public sealed class WorldQueries
    {
        private readonly WorldData _world;

        // this creates the dictionary,value being the Location.cs and the key being int.
        private readonly Dictionary<int, Location> _locationsByID = new();

        private readonly Dictionary<int, Location> 

        public WorldQueries(WorldData world)
        {
            _world = world ?? throw new ArgumentNullException(nameof(world));

            // this lopp goes one by one in location and adds it to _locationByid
            foreach (Location location in _world.Locations)
            {
                _locationsByID.Add(location.Id, location);
            }
        }

        public Location? FindLocationById(int id)
        {
            // TryGetValue parses data from the dictionary _locationsByID and then returns it, if not found = null
            if (_locationsByID.TryGetValue(id, out Location? location))
            {
                return location;
            }
            return null;
        }

        public IReadOnlyList<Connection> FindOutgoingConnections(int fromLocationId)
        {
            var result = new List<Connection>();

            for (int i = 0; i < _world.Connections.Count; ++i)
            {
                Connection connection = _world.Connections[i];
                if (connection.FromLocationId == fromLocationId)
                {
                    result.Add(connection);
                }
            }

            return result;
        }
    }
}
