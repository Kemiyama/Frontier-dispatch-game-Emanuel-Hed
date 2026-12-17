#nullable enable

using System;
using System.Collections.Generic;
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
        private readonly Dictionary<int, Location> _locationsById = new();

        private readonly Dictionary<int, List<Connection>> _outGoingConnections = new();

        public WorldQueries(WorldData world)
        {
            _world = world ?? throw new ArgumentNullException(nameof(world));

            // this lopp goes one by one in location and adds it to _locationByid. initialization
            foreach (Location location in _world.Locations)
            {
                _locationsById.Add(location.Id, location);
            }

            foreach (Connection connection in _world.Connections)
            {
                // ! = not, it looks for a existing list for the starting location. So the code block runs if not found.
                if (!_outGoingConnections.TryGetValue(connection.FromLocationId, out List<Connection> outConnections))
                {
                    // makes a new list. And stores that new list into _outgoing connections
                    outConnections = new List<Connection>();
                    _outGoingConnections.Add(connection.FromLocationId, outConnections);
                }
                // adds a connection to the new list
                outConnections.Add(connection);
            }
        }

        public Location? FindLocationById(int id)
        {
            // TryGetValue parses data from the dictionary _locationsByID and then returns it, if not found = null
            if (_locationsById.TryGetValue(id, out Location? location))
            {
                return location;
            }
            return null;
        }

        public IReadOnlyList<Connection> FindOutgoingConnections(int fromLocationId)
        {
            {
                // if we try to get value from outgoing connections we return connections from one location.
                if (_outGoingConnections.TryGetValue(fromLocationId, out List<Connection>? connection))
                {
                    return connection;
                }
            }
            
            // Returns list with new info on connections between nodes
            return new List <Connection>();
        }
    }
}
