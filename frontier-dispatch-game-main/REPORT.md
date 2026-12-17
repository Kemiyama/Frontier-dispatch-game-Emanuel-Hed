# REPORT.md - Individual Assignment

Keep this concise and specific to your implementation.

## 1. Initial analysis

- How are locations and connections represented in the baseline
- Answer: Locations are represented as a ID, Name, Position and a type. For an example > "734, Stockholm, WorldPosition, City". 
Connections are represented as "FromLocationId, ToLocationId and TravelCost". Both classes have constructors. 
WorldData then takes the data from both Locations and Connectins, copies the collections from the lists and then copies it into arrays. 
Which is then passed through the WorldData Constructor. The WorldQueries searches through the stored data in WorldData. 
"FindLocationById" Goes through the whole world.locations.count one by one with ++i, untill it finds the right one and returns. 
"FindoutGoingConnections" iterates through the connections array to find all connections orignating from a specific location.

- Which operations appear frequent?
- Answer: Finding by ID is a frequent use case. The baseline uses linear search, going through one by one in the locations collection til it finds the right one. 
This quickly becomes inefficent when searching through a large collection.

- Which operation(s) do you predict may scale poorly?
- Answer: And this way of doing things when searching throughout a large list is inefficient due to how much actuall computing power and time is wasted. 
Which both in hindsight can be negiable, but only negiable in small scale sitiuations.
When working with bigger databases this quickly builds up and makes everything worse fast.
Example: Imagine you have 2,500 locations and then you have to preform 5000 searches. That is 2500x5000 and is then 12,500,000 searches.

- What will you investigate first?
- Answer: How i would instead, make the list into a Dictionary so you need not search though thousands of cases. Instead the data will already be set in dictionary so when you then parse for a index you get it right away. 
And a dictionary lookup has an average time complexity of o(1) much faster than the current linear search which is o(n)

## 2. Data representation

Describe important changes/retained choices, operations affected, and time/memory trade-offs.

Answer: The baseline WorldQueries.cs implementation is inefficient when performing repeated lookups. It currently searches through locations one by one in a list, which has a time complexity of O(L).

To improve this, i added dictionary using the location ID as the key and the corresponding Location object as the value. The dictionary is populated in the WorldQueries constructor. This changes the average lookup complexity from O(L) to O(1).

I also added a second dictionary for outgoing connections. The location ID is used as the key, while the value is a list of connections originating from that location. This avoids scanning the entire connections collection every time outgoing connections are requested.

The trade-off is that both dictionaries require additional memory and must be initialized when WorldQueries is constructed. However, this preparation reduces the amount of work required during repeated lookups.

Think of a huge RTS game where the game constantly needs to locate specific units or locations. Being able to retrieve that data quickly can make a significant difference in performance.


## 3. Algorithms and adaptation

Okay, so the FindRoute() works like this. We first establish the data structures and variables. We then do a while loop that uses the priority queue to go through the locations, always returning the item with the lowest priority (lowest accumulated travel cost).

We then initialize the list of outgoing connections so we can do a foreach loop through the connections leaving our current location, NOT every edge in the entire world.

Here in this foreach loop, we add up the travel cost of the current connection and the distance we've already travelled. This gives us the newCost, which is our accumulated travel cost.

We then check if that new cost is actually cheaper than the cost we ALREADY know for reaching that location. If it is, we update the cost, remember where we came from using _previousLocations, and add the updated location to the priority queue.

Once the search is finished, we check whether the goal location was ever reached. If it wasn't, we return an unsuccessful RouteResult.

If the goal was reached, we reconstruct the route by starting at the goal and following _previousLocations backwards until we reach the starting location. We then reverse the list so that the location IDs are in the correct order, starting location first and goal at the end. So basically, we work backwards to build the route, then reverse it.

ReachabilityQuery uses pretty much the same ideas as Dijkstra. It also uses a priority queue and keeps track of accumulated travel costs. The main difference is that instead of searching for one specific goal, it searches for ALL locations that can be reached within a given travel budget.

Whenever the accumulated cost exceeds the budget, we stop exploring that route. This way we only include locations that are reachable within the given budget.

## 4. Complexity

● Find location by ID

Representation: Dictionary

Complexity: Average O(1)

My WorldQueries uses a dictionary and looks up locations using the TryGetValue() method. This is WAY more efficient because dictionaries use hashing instead of going through a list one by one.

● Get outgoing connections

Representation: Dictionary of Lists

Complexity: Average O(1) lookup

Here I also created a dictionary. Most of these changes are about using dictionaries instead of lists that have to be searched one by one. I use TryGetValue() AGAIN to retrieve the outgoing connections belonging to a location.

● Priority queue enqueue

Representation: Binary min-heap

Complexity: O(log n)

Mine is made as a binary min-heap priority queue. When you insert an item, it starts at the bottom and moves upwards, comparing its priority with its PARENT until the heap property is restored.

● Priority queue dequeue-min

Representation: Binary min-heap

Complexity: O(log n)

When you remove an item, you remove the smallest item, which is the root node. The last item in the list then gets pushed to the top, and we compare it with its children as it moves downwards. So there can be quite a lot of switches before the heap is restored.

Complexity is AgAIn O(log n)

● Route finding

Representation: Dijkstra + binary min-heap

Complexity: O((V + E) log V)

THE BIG ONE. My Dijkstra uses a priority queue, a dictionary for distances, a dictionary for tracking previous locations, and outgoing connection lookups. With a binary heap, the standard time complexity of Dijkstra is O((V + E) log V).

## 5. Correctness and testing

I now have 7 TESTS, covering the priority queue, Dijkstra, ReachabilityQuery and WorldQueries.

For the prio queue. Its tesites with the lowestr prio first. This makes sure that the min heap is actually working as planned.

For Dijkstra, I test that starting and ending at the same location returns a route with zero cost. I also added a test where there are two possible routes to the goal. One route has fewer connections but costs more, while the other has more connections but is cheaper. This makes sure Dijkstra actually chooses the lowest total travel cost instead of simply choosing the route with fewer connections.

For ReachabilityQuery, I test that a zero travel budget still includes the starting location at zero cost.

For WorldQueries, I test that finding a location by ID returns the correct location, that a missing ID returns null, and that outgoing connection lookups only return connections belonging to the requested starting location.

All 7 tests pass in both Debug and Release configurations.

## 6. Performance investigation


OPTIMIZED WORLDQUERIES
Measurement	        Test 1     Test 2 -     Test 4      Average
Preparation	        5.161 ms   4.899 ms	    4.896 ms	4.985 ms
Runtime	            17 ms	   18 ms	    17 ms	    17.33 ms
Allocated	        40 B	   40 B	        40 B	    40 B

ORIGINAL WORLDQUERIES
Measurement	        Test 1	   Test 2	    Test 3	    Average
Preparation	        0.064 ms   0.064 ms	    0.063 ms	0.0637 ms
Runtime	            7580 ms	   7675 ms	    7756 ms	    7670.33 ms
Allocated	        41.96 MiB  41.96 MiB	41.96 MiB	41.96 MiB

## 7. Development reflection

I compared my original WorldQueries implementation against my optimized version using the same medium-sized world and 500,000 query iterations. I also tested with 500,000,000 which was apparently too much... the integer arithmetic overflowed. Apparently thats a thing, so i removed it.

anyways how is the average of prep time, runtime (500,000 queries) and allocated memory.

______________________________________________________________________
Preparation time - Original: 0.064 ms - Optimized: ~4.985 ms

Runtime (500,000 queries) - Original: ~7,670 ms - Optimized: ~17.33 ms

Allocated memory Original: 44,000,040 bytes - Optimized: 40 bytes
______________________________________________________________________

Preparation:

The original implementation barely needed any preparation since it only stored a reference to the world. My optimized version has to go through all locations and connections and build two dictionaries first. This makes preparation slower, but it's a trade-off I'm willing to make for much faster repeated queries.

Runtime:

THIS is where the difference becomes HUGE. The original implementation had to search through lists to find locations and outgoing connections. My optimized version uses dictionaries and TryGetValue() instead. This reduced the average lookup complexity to O(1).

The original workload took approximately 7,670 ms, while the optimized version took around 17.33 ms. That's roughly 443 times faster!

Memory allocation:

The original implementation created a new List<Connection> every time FindOutgoingConnections() was called. With 500,000 iterations, this caused a lot of unnecessary allocations.

My optimized implementation creates the connection lists during preparation and reuses them when queried. This reduced the measured allocations from 44,000,040 bytes to just 40 bytes during the query workload.

Overall, the optimized version takes longer to prepare, but the improvement in repeated runtime performance and memory allocation is MASSIVE. Also just very cool in general how optimized code can change so much, it really makes you wonder the theoritcal possiblites of what you can actually do. Imagine a whole new computing system thats better than binary. And on top of that system ITS JUST BETTER WITH EVERYTHING

## 8. Tools and AI assistance

Yes, I used ChatGPT as a learning and debugging aid during this assignment. I had a really hard time translating my ideas into working code, so I asked for help fixing and understanding parts of my implementation. Thinking about the logic was much easier for me. Putting that logic into actual code was WAY, WAY harder.

I reviewed and adapted the suggestions rather than treating generated code as a finished solution. I ran the tests and benchmarks myself and used follow-up questions to improve my understanding of the implementation and its complexity. And yes, there were a bunch of stupid questions along the way.

My main goal was to develop a data structure mindset: understanding what fits where, why a particular data structure is suitable, and why the implementation works the way it does. I admit that I am not fully proficient in this yet, but I have a much better general understanding than when I started.

At the beginning of this course, I felt like a dumb idiot who didn't belong. Now I feel like I'm actually learning, and that's something I'm genuinely kinda happy about.

I remain responsible for the submitted code and the decisions made during development.

## 9. VG extension

Only if attempting VG: heuristic, traversal constraints, correctness, and Dijkstra/A* comparison.
