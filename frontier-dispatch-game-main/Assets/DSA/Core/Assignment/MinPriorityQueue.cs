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
            if (_heap.Count == 0)
            {
                throw new InvalidOperationException("Queue is empty");
            }

            Entry minEntry = _heap[0];

            int lastIndex = _heap.Count - 1;

            _heap[0] = _heap[lastIndex];
            _heap.RemoveAt(lastIndex);

            int parentIndex = 0;

            while (true)
            {
                int leftChildIndex = 2 * parentIndex + 1;
                int rightChildIndex = 2 * parentIndex + 2;

                if (leftChildIndex >= _heap.Count)
                {
                    break;
                }

                int smallestChildIndex = leftChildIndex;

                if (rightChildIndex < _heap.Count &&
                    _heap[rightChildIndex].Priority < _heap[leftChildIndex].Priority)
                {
                    smallestChildIndex = rightChildIndex;
                }

                if (_heap[parentIndex].Priority <= _heap[smallestChildIndex].Priority)
                {
                    break;
                }

                Entry temp = _heap[parentIndex];
                _heap[parentIndex] = _heap[smallestChildIndex];
                _heap[smallestChildIndex] = temp;

                parentIndex = smallestChildIndex;
            }

            return minEntry.Item;
        }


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
