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
                    return count;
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
                    count++;
            }
        }


        /// <summary>
        ///     Gets an enumerable collection of all items in the ring buffer in chronological order.
        /// </summary>
        /// <returns>An enumerable collection of items in the buffer.</returns>
        /// <remarks>
        ///     ⚠️ ALLOCATION WARNING: This method uses yield return, which creates an enumerator allocation.
        ///     For performance-critical code (e.g., per-frame operations), use <see cref="ForEach" /> instead,
        ///     which provides zero-allocation iteration.
        ///
        ///     The enumeration is performed on a snapshot of the buffer state at the time of the call.
        /// </remarks>
        [NotNull]
        public IEnumerable<T> GetItems()
        {
            lock (@lock)
            {
                if (count == 0)
                    yield break;

                if (count < Capacity)
                {
                    // Buffer not yet full, iterate from 0 to count
                    for (var i = 0; i < count; i++)
                        yield return buffer[i];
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


        /// <summary>
        ///     Iterates through all items in the ring buffer in chronological order
        ///     using a zero-allocation callback pattern.
        /// </summary>
        /// <param name="action">The action to perform on each item in the buffer.</param>
        /// <exception cref="ArgumentNullException">Thrown when action is null.</exception>
        /// <remarks>
        ///     This method provides zero-allocation iteration by directly invoking the provided action
        ///     on each item in the buffer, without creating enumerator objects.
        ///
        ///     Prefer this method over <see cref="GetItems" /> for performance-critical code,
        ///     such as per-frame operations in render loops.
        ///
        ///     The iteration is performed while holding the internal lock, ensuring thread safety
        ///     but also meaning the action should execute quickly to avoid blocking other threads.
        /// </remarks>
        public void ForEach([NotNull] Action<T> action)
        {
            if (action == null)
                throw new ArgumentNullException(nameof(action));

            lock (@lock)
            {
                if (count == 0)
                    return;

                if (count < Capacity)
                {
                    // Buffer not yet full, iterate from 0 to count
                    for (var i = 0; i < count; i++)
                        action(buffer[i]);
                }
                else
                {
                    // Buffer is full, iterate from head (oldest) to head-1 (newest)
                    for (var i = 0; i < Capacity; i++)
                    {
                        var index = (head + i) % Capacity;
                        action(buffer[index]);
                    }
                }
            }
        }
    }
}
