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

Explain your route finder at a useful high level and how the travel-budget query adapts the same ideas.

## 4. Complexity

| Operation | Your representation/algorithm | Complexity | Short explanation |
| --- | --- | --- | --- |
| Find location by ID | | | |
| Get outgoing connections | | | |
| Priority queue enqueue | | | |
| Priority queue dequeue-min | | | |
| Route finding | | | |

## 5. Correctness and testing

Important tests/edge cases and what they demonstrate.

## 6. Performance investigation

Record reproducible before/after measurements for loading/preparation, repeated runtime work, and relevant allocation behavior. Explain what changed and why.

## 7. Development reflection

Describe one bug, wrong assumption, failed approach, or surprising result and how you investigated it.

## 8. Tools and AI assistance

Briefly describe relevant assistance, if any.

## 9. VG extension

Only if attempting VG: heuristic, traversal constraints, correctness, and Dijkstra/A* comparison.
