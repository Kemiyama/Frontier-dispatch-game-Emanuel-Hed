using System;
using System.Collections.Generic;

namespace FrontierDispatch.Core
{
    // Assignment Phase 5. Adapt shortest-path reasoning to a travel-cost budget.

    /// <summary>
    /// Finds locations that can be reached from a starting location without
    /// exceeding a maximum total travel cost.
    ///
    /// This is an adaptation of shortest-path reasoning: instead of searching
    /// for one goal, the query determines the cheapest known cost to every
    /// location that fits within the supplied budget.
    ///
    /// This class is intentionally incomplete in the assignment starter.
    ///
    /// What do we mean by "query"? In this context, a query is simply a one-time search for information.
    /// </summary>
    public sealed class ReachabilityQuery
    {
        private readonly WorldData _world;

        // we need this so we know all reachable locations

        private readonly WorldQueries _worldQueries;


        /// <summary>
        /// Creates a reachability query operating on the supplied world.
        /// </summary>
        public ReachabilityQuery(WorldData world)
        {
            _world = world ?? throw new ArgumentNullException(nameof(world));
            _worldQueries = new WorldQueries(_world);
        }

        /// <summary>
        /// Returns reachable location IDs mapped to their cheapest known
        /// travel cost from the starting location.
        ///
        /// Only locations whose cheapest cost is within maxTravelCost should
        /// be included. The starting location has cost 0.
        /// </summary>
        /// 

        // Example Findreachable(1,10) one being the starting location, and then the allotted amount available for travel
        public IReadOnlyDictionary<int, int> FindReachable(int startLocationId, int maxTravelCost)
        {

            // This will store location ID, and cheapest known travel cost

            Dictionary<int, int> CheapestCosts = new();

            MinPriorityQueue<(int LocationId, int Cost)> queue = new();

            // this intializes the starting location

            CheapestCosts[startLocationId] = 0;
            queue.Enqueue((startLocationId, 0), 0);

            while (queue.Count > 0)
            {
                // removes the location with the lowest prio

                (int LocationId, int Cost) current = queue.Dequeue();

                // Gives us its ID.

                int currentLocationId = current.LocationId;

                if (current.Cost != CheapestCosts[currentLocationId])
                {
                    continue;
                }
                
                // Basically a check to see if you've gone over the given budget

                if (current.Cost > maxTravelCost)
                {
                    break;
                }

                // This fetches all out going connections leaving the one we're currently exploring

                IReadOnlyList<Connection> outgoingConnections =
                    _worldQueries.FindOutgoingConnections(currentLocationId);

                // This goes node by node checking each connected node.

                foreach (Connection edge in outgoingConnections)
                {
                    // gives us the ID we're taveling towards

                    int nextLocationId = edge.ToLocationId;

                    // adds up our accumlated travel cost

                    int newCost = CheapestCosts[currentLocationId] + edge.TravelCost;

                    if (newCost > maxTravelCost)
                    {
                        continue;
                    }

                    // same condition from dijkstra, checking if we've reached this location before
                    // Or, Check if we have already reached it and found a cheaper route. And if either is true; return true

                    if (!CheapestCosts.ContainsKey(nextLocationId) || 
                        newCost < CheapestCosts[nextLocationId])
                    {
                        CheapestCosts[nextLocationId] = newCost;

                        queue.Enqueue((nextLocationId, newCost), newCost);
                    }
                }
                return CheapestCosts;
            }

            // TODO: adapt shortest-path reasoning to the travel-cost budget.
            throw new NotImplementedException();
        }
    }
}
