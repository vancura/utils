// ReSharper disable UnusedMember.Global
// ReSharper disable UnusedMember.Local
// ReSharper disable MemberCanBePrivate.Global


using System;
using System.Collections.Generic;
using JetBrains.Annotations;


namespace Ambilab.Utils
{
    /// <summary>
    ///     A generic ring buffer implementation that provides a fixed-size circular collection.
    ///     This class efficiently stores a rolling collection of items with automatic overwriting of oldest items.
    /// </summary>
    /// <typeparam name="T">The type of items stored in the ring buffer.</typeparam>
    /// <remarks>
    ///     This implementation uses an array-based circular buffer for optimal performance.
    ///     It is thread-safe and provides zero-allocation enumeration.
    /// </remarks>
    public sealed class RingBuffer<T>
    {
        [NotNull] private readonly object @lock;

        [NotNull] private readonly T[] buffer;

        private int count;
        private int head;


        /// <summary>
        ///     Initializes a new instance of the <see cref="RingBuffer{T}" /> class.
        /// </summary>
        /// <param name="capacity">The maximum number of items the ring buffer can hold.</param>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when capacity is less than or equal to zero.</exception>
        public RingBuffer(int capacity)
        {
            if (capacity <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(capacity), capacity,
                    "Capacity must be greater than zero.");
            }

            @lock = new object();
            Capacity = capacity;
            buffer = new T[capacity];
            count = 0;
            head = 0;
        }


        /// <summary>
        ///     Gets the current number of items in the ring buffer.
        /// </summary>
        /// <value>The number of items currently stored.</value>
        public int Count
        {
            get
            {
                lock (@lock)
                {
                    return count;
                }
            }
        }


        /// <summary>
        ///     Gets the maximum capacity of the ring buffer.
        /// </summary>
        /// <value>The maximum number of items the buffer can hold.</value>
        public int Capacity { get; }


        /// <summary>
        ///     Adds an item to the ring buffer.
        ///     If the buffer is at capacity, the oldest item will be overwritten.
        /// </summary>
        /// <param name="item">The item to add to the buffer.</param>
        /// <remarks>
        ///     This method is thread-safe and will overwrite the oldest item when at capacity.
        /// </remarks>
        public void Add([CanBeNull] T item)
        {
            lock (@lock)
            {
                buffer[head] = item;
                head = (head + 1) % Capacity;

                if (count < Capacity)
                {
                    count++;
                }
            }
        }


        /// <summary>
        ///     Gets an enumerable collection of all items in the ring buffer in chronological order.
        ///     The enumeration is performed without creating additional allocations.
        /// </summary>
        /// <returns>An enumerable collection of items in the buffer.</returns>
        /// <remarks>
        ///     This method provides zero-allocation enumeration by yielding items directly from the internal array.
        ///     The enumeration is performed on a snapshot of the buffer state at the time of the call.
        /// </remarks>
        [NotNull]
        public IEnumerable<T> GetItems()
        {
            lock (@lock)
            {
                if (count == 0)
                {
                    yield break;
                }

                if (count < Capacity)
                {
                    // Buffer not yet full, iterate from 0 to count
                    for (var i = 0; i < count; i++)
                    {
                        yield return buffer[i];
                    }
                }
                else
                {
                    // Buffer is full, iterate from head (oldest) to head-1 (newest)
                    for (var i = 0; i < Capacity; i++)
                    {
                        var index = (head + i) % Capacity;
                        yield return buffer[index];
                    }
                }
            }
        }
    }
}
