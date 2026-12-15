using System;
using System.Collections.Generic;

namespace FrontierDispatch.Core
{
    // Assignment Phase 3. Implement as a binary min-heap.

    /// <summary>
    /// A minimum-priority queue implemented as a binary min-heap.
    ///
    /// Items with lower integer priority values should be returned before
    /// items with higher priority values.
    ///
    /// This class is intentionally incomplete in the assignment starter.
    /// </summary>
    public sealed class MinPriorityQueue<T>
    {
        // The list stores the physical representation of the binary heap.
        // Your implementation is responsible for preserving the min-heap invariant.
        private readonly List<Entry> _heap = new List<Entry>();

        /// <summary>
        /// Number of items currently stored in the queue.
        /// </summary>
        public int Count => _heap.Count;

        /// <summary>
        /// Adds an item with the supplied priority.
        /// Lower priority values are removed before higher priority values.
        /// </summary>
        public void Enqueue(T item, int priority)
        {
            _heap.Add(new Entry(item, priority));

            // Returns the count of list -1
            int childIndex = _heap.Count - 1;

            while (childIndex > 0)
            {
                // This finds its parent
                int parentIndex = (childIndex - 1) / 2;

                // compares priorities between parent and child
                if (_heap[parentIndex].Priority <= _heap[childIndex].Priority)
                {
                    break;
                }
                // swaps, while using temp so we dont overwrite when swapping
                // Swap parent to Temp. Then the parent gets the child value, swap happens at last line
                Entry temp =_heap[parentIndex];
                _heap[parentIndex] = _heap[childIndex];
                _heap[childIndex] = temp;

                childIndex = parentIndex;

            }
            
        }

        /// <summary>
        /// Returns the minimum-priority item without removing it.
        /// </summary>
        /// <exception cref="InvalidOperationException">
        /// Thrown when the queue is empty.
        /// </exception>
        public T Peek()
        {
            if (_heap.Count == 0)
            {
                throw new InvalidOperationException("Queue is empty");
            }

            return _heap[0].Item;
        }

        /// <summary>
        /// Removes and returns the minimum-priority item.
        /// </summary>
        /// <exception cref="InvalidOperationException">
        /// Thrown when the queue is empty.
        /// </exception>
        public T Dequeue()
        {
            // if the queue is empty, execption is thrown.
            if (_heap.Count == 0)
            {
                throw new InvalidOperationException("Queue is empty");
            }

            // here we save the root of the heap, cause we gonna rearange
            Entry minEntry = _heap[0];
            // here we save the last index, the one right outmost
            int lastIndex = _heap.Count - 1;

            // here we move the right most index to the root. This creates duplicates, so we remove the lastindex 
            _heap[0] = _heap[lastIndex];
            _heap.RemoveAt(lastIndex);

            int parentIndex = 0;

            // while true that goes on forever until "break";
            while (true)
            {
                // this calculates the positons of the children of parent node
                int leftChildIndex = 2 * parentIndex + 1;
                // RightChildindex is always gonna be to the right,due to +2 not +1
                int rightChildIndex = 2 * parentIndex + 2;

                // Checking if there is left child, and if there is none we break. Cause if we dont have a left child we dont have a right one
                if (leftChildIndex >= _heap.Count)
                {
                    break;
                }

                // Initially assume the left child has the lowest priority.
                int smallestChildIndex = leftChildIndex;


                // So here we compare the rightchildindex value returned with the count. 
                // If rightchildindex has value same or bigger than heap.count it returns false.
                if (rightChildIndex < _heap.Count &&
                    // here we're comparing if the rightchildindex is bigger than the left one
                    // cause we want the smaller child to be considered the first when going down the heap tree
                    _heap[rightChildIndex].Priority < _heap[leftChildIndex].Priority)
                {
                    // if both conditions return true the smallest index must be the rightchild
                    smallestChildIndex = rightChildIndex;
                }

                // checking if the samllestchildindex is bigger than its parent, if it is we break.
                // but during dequeue we break that rule. SWAG
                if (_heap[parentIndex].Priority <= _heap[smallestChildIndex].Priority)
                {
                    // The code block is done executing after this point
                    break;
                }

                // here we finally swap, we set a entry temp to the parent index. 
                // Then we give the parent index the same value as the smallestchildindex,
                // Now we have duplicate values so we finally swap out the parent index with the samllest child index.

                // also we do this swap thing cause apparently theres really no smooth way to swap out entries.

                Entry temp = _heap[parentIndex];
                _heap[parentIndex] = _heap[smallestChildIndex];
                _heap[smallestChildIndex] = temp;



                parentIndex = smallestChildIndex;
            }
            // now we return the item we removed from the heap
            return minEntry.Item;
        }

        // this holds item and priority to the index. So this is actually where game design comes to play.
        private readonly struct Entry
        {
            public Entry(T item, int priority)
            {
                Item = item;
                Priority = priority;
            }

            public T Item { get; }
            public int Priority { get; }
        }
    }
}
