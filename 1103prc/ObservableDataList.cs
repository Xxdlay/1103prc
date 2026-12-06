using System.Collections.Generic;

namespace Homework
{
    internal class ObservableDataList
    {
        public delegate void CollectionActionHandler(string info);

        public event CollectionActionHandler ItemAdded;
        public event CollectionActionHandler ItemRemoved;
        public event CollectionActionHandler ItemUpdated;

        private List<string> _items;

        public ObservableDataList()
        {
            _items = new List<string>();
        }

        public void Add(string item)
        {
            _items.Add(item);
            if (ItemAdded != null)
            {
                ItemAdded.Invoke($"ADDED: {item}");
            }
        }

        public void Remove(string item)
        {
            bool removed = _items.Remove(item);
            if (removed && ItemRemoved != null)
            {
                ItemRemoved.Invoke($"REMOVED: {item}");
            }
        }

        public void Update(int index, string newItem)
        {
            if (index >= 0 && index < _items.Count)
            {
                string oldItem = _items[index];
                _items[index] = newItem;
                if (ItemUpdated != null)
                {
                    ItemUpdated.Invoke($"UPDATED [{index}]: '{oldItem}' -> '{newItem}'");
                }
            }
        }
    }
}