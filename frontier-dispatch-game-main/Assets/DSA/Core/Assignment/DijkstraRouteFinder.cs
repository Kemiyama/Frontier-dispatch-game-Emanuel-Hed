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

        private readonly WorldQueries _worldQueriesScript;
       

        /// <summary>
        /// Constructor. Creates a route finder operating on the supplied world.
        /// </summary>
        public DijkstraRouteFinder(WorldData world)
        {
            _worldScript = world ?? throw new ArgumentNullException(nameof(world));
            _worldQueriesScript = new WorldQueries(_worldScript);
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

            MinPriorityQueue<(int LocationId, int Cost)> queue = new();

            int expandedCount = 0;

            _distancesTraveled[startLocationId] = 0;
            queue.Enqueue((startLocationId, 0), 0);

            
            while (queue.Count > 0)
            {
                // Queue.Dequeue returns the index with lowest priorty. 

                (int LocationId, int cost) current = queue.Dequeue();

                int currentLocationId = current.LocationId;
                if (current.cost != _distancesTraveled[currentLocationId])
                {
                    continue;
                }


                if (currentLocationId == goalLocationId)
                {
                    break;
                }

                expandedCount++;

                // Here we initialize the list

                IReadOnlyList<Connection> outgoingConnections =
                    _worldQueriesScript.FindOutgoingConnections(currentLocationId);

                // we then go through each outgoing connection

                foreach (Connection edge in outgoingConnections)
                {
                    int nextLocationId = edge.ToLocationId;

                    // This parses the value from id and adds it into travel edge cost. 
                    // So its more like distance traveled plus the cost of next travel

                    int newCost = _distancesTraveled[currentLocationId] + edge.TravelCost;

                    // If next location does NOT exist in our already traveled dictionary its true
                    // But if the new cost is cheaper than the cost we already know, also true

                    if (!_distancesTraveled.ContainsKey(nextLocationId) || newCost < _distancesTraveled[nextLocationId])
                    {
                        // this is the cost of the accumulated travel cost, so example after 3 travels its 7(0+2+5)

                        _distancesTraveled[nextLocationId] = newCost;

                        // this stores the locations we came from.

                        _previousTraveled[nextLocationId] = currentLocationId;

                        queue.Enqueue((nextLocationId, newCost), newCost);
                    }
                }
            }

            if (!_distancesTraveled.ContainsKey(goalLocationId))
            {
                return new RouteResult(false, new List<int>(), 0, expandedCount);
            }

            // And this list will contain the IDs in order, the starting location and the goal.

            List<int> route = new();

            int currentId = goalLocationId;

            // This becomes false when both are the same, so at the end of the loop

            while (currentId != startLocationId)
            {
                route.Add(currentId);

                // looks up where the other iterations come from, so it goes one by one in the previoustravled list

                currentId = _previousTraveled[currentId];
            }

            route.Add(startLocationId);
            route.Reverse();

            return new RouteResult(true, route, _distancesTraveled[goalLocationId], expandedCount);

            throw new NotImplementedException();
        }
    }
}
