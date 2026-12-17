using System;
using NUnit.Framework;
using FrontierDispatch.Core;

namespace FrontierDispatch.Tests
{
    /// <summary>
    /// Small contract examples for later assignment phases.
    ///
    /// These are not an exhaustive assignment test suite.
    /// Students are expected to enable the relevant tests as they reach each
    /// phase and add meaningful tests of their own, including edge cases.
    /// </summary>
    public sealed class AssignmentStarterTests
    {
        // These tests document later assignment contracts without making the
        // untouched baseline red. Remove Ignore when you reach the named phase.

        [Test]
        public void PriorityQueue_EnqueueAndDequeue_ReturnsLowestPriorityFirst()
        {
            var queue = new MinPriorityQueue<string>();
            queue.Enqueue("expensive", 9);
            queue.Enqueue("cheap", 2);
            queue.Enqueue("medium", 5);
            Assert.That(queue.Dequeue(), Is.EqualTo("cheap"));
        }

        [Test]
        public void Dijkstra_StartEqualsGoal_ReturnsZeroCostRoute()
        {
            var finder = new DijkstraRouteFinder(WorldDatasetFactory.CreateSmall());
            RouteResult result = finder.FindRoute(0, 0);
            Assert.That(result.Found, Is.True);
            Assert.That(result.TotalCost, Is.EqualTo(0));
            Assert.That(result.LocationIds, Is.EqualTo(new[] { 0 }));
        }

        [Test]
        public void Reachability_ZeroBudget_IncludesStartAtZeroCost()
        {
            var query = new ReachabilityQuery(WorldDatasetFactory.CreateSmall());
            var result = query.FindReachable(0, 0);
            Assert.That(result.ContainsKey(0), Is.True);
            Assert.That(result[0], Is.EqualTo(0));
        }


        [Test]
        public void Dijkstra_ChoosesCheapestRoute_EvenWithMoreConnections()
        {
            // Arrange: create five locations.
            var locations = new[]
            {
            new Location(0, "Start", new WorldPosition(0, 0), "Base"),
            new Location(1, "A", new WorldPosition(1, 0), "Base"),
            new Location(2, "B", new WorldPosition(0, 1), "Base"),
            new Location(3, "Goal", new WorldPosition(3, 0), "Base"),
            new Location(4, "C", new WorldPosition(2, 1), "Base")
            };

            // Route A: 0 -> 1 -> 3 = 20
            // Route B: 0 -> 2 -> 4 -> 3 = 8
            var connections = new[]
            {
            new Connection(0, 1, 10),
            new Connection(1, 3, 10),

            new Connection(0, 2, 2),
            new Connection(2, 4, 2),
            new Connection(4, 3, 4)
            };

            var world = new WorldData(locations, connections);
            var finder = new DijkstraRouteFinder(world);

            // Act
            RouteResult result = finder.FindRoute(0, 3);

            // Assert
            Assert.That(result.Found, Is.True);
            Assert.That(result.TotalCost, Is.EqualTo(8));
            Assert.That(result.LocationIds, Is.EqualTo(new[] { 0, 2, 4, 3 }));
        }

    }
}
