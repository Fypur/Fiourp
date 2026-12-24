using System;
using System.Collections.Generic;
using System.Linq;

namespace Fiourp
{
    /// <summary>
    /// Adding or removing elements in this list doesn't happen instantly, but only when ProcessChanges is called
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class DeferredList<T>
    {
        private List<T> items = new();
        private Queue<T> pendingAdd = new();
        private Queue<T> pendingRemove = new();

        public IReadOnlyList<T> Items => items;

        public DeferredList() { }

        public DeferredList(IEnumerable<T> initialItems)
        {
            items.AddRange(initialItems);
        }

        public void Add(T item) => pendingAdd.Enqueue(item);
        public void Remove(T item) => pendingRemove.Enqueue(item);
        public void ProcessChanges() => ProcessChanges(null, null);

        public void ProcessChanges(Action<T> onAdded, Action<T> onRemoved)
        {
            while (pendingRemove.Count > 0)
            {
                var item = pendingRemove.Dequeue();

                //Already removed, or removed before it was ever added: onRemoved must not run for it
                if (!items.Contains(item))
                {
                    if (pendingAdd.Contains(item))
                        pendingAdd = new Queue<T>(pendingAdd.Where((pending) => !EqualityComparer<T>.Default.Equals(pending, item)));
                    continue;
                }

                onRemoved?.Invoke(item);
                items.Remove(item);
            }
            while (pendingAdd.Count > 0)
            {
                var item = pendingAdd.Dequeue();

                items.Add(item);
                onAdded?.Invoke(item);
            }
        }
    }
}