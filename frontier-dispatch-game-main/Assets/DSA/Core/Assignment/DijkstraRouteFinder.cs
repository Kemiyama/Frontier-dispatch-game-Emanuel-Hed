using System;
using System.Collections.Generic;

namespace FrontierDispatch.Core
{
    // Assignment Phase 4.

    /// <summary>
    /// Finds minimum-total-cost routes through a Frontier Dispatch world
    /// using Dijkstra's shortest-path algorithm.
    ///
    /// This class is intentionally incomplete in the assignment starter.
    /// It should eventually use the student's prepared world representation
    /// and MinPriorityQueue implementation.
    /// </summary>
    public sealed class DijkstraRouteFinder
    {
        private readonly WorldData _worldScript;

        private readonly Connection _connectionScript;

        private readonly WorldQueries _worldQueriesScript;
       

        /// <summary>
        /// Constructor. Creates a route finder operating on the supplied world.
        /// </summary>
        public DijkstraRouteFinder(WorldData world)
        {
            

            _worldScript = world ?? throw new ArgumentNullException(nameof(world));
        }

        /// <summary>
        /// Finds a minimum-total-travel-cost route from the start location
        /// to the goal location.
        ///
        /// A successful RouteResult should contain the route as location IDs,
        /// including both the start and goal locations.
        /// </summary>
        public RouteResult FindRoute(int startLocationId, int goalLocationId)
        {
            // Remembers the cheapst know to cost to each location
            Dictionary<int, int> _distancesTraveled = new();
            // Stores the last location we came from
            Dictionary<int, int> _previousTraveled = new();

            // Which location we should explore next.
            MinPriorityQueue<int> queue = new();

            _distancesTraveled[startLocationId] = 0;
            queue.Enqueue(startLocationId, 0);

            
            while (queue.Count > 0)
            {
                // Queue.Dequeue returns the index with lowest priorty. 
                int currentLocationId = queue.Dequeue();

                // Here we initialize the list
                IReadOnlyList<Connection> outgoingConnections =
                    _worldQueriesScript.FindOutgoingConnections(currentLocationId);

                // we then go through each outgoing connection
                foreach (Connection edge in outgoingConnections)
                {
                    int nextLocationId = edge.ToLocationId;

                    int newCost = _distancesTraveled[currentLocationId] + edge.TravelCost;
                }
                  

            }

            throw new NotImplementedException();
        }
    }
}
