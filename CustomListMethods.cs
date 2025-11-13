namespace CustomListMethods
{
    public class CustomListMethods<T>
    {
        private T[] _items;
        public int Count { get; private set; }
        public int Capacity => _items.Length;

        public CustomListMethods(int capacity = 4)
        {
            _items = new T[capacity];
        }

        private void EnsureCapacity(int min)
        {
            
            if (min <= Capacity) return;

            int newCapacity = Capacity == 0 ? 4 : Capacity * 2;
            if (newCapacity < min)
                newCapacity = min;

            Array.Resize(ref _items, newCapacity);
        }


        public void Add(T item)
        {
            EnsureCapacity(Count + 1);
            _items[Count++] = item;
        }

        public void AddRange(T[] items)
        {
            EnsureCapacity(Count + items.Length);
            foreach (var x in items)
                _items[Count++] = x;
        }

        public void Insert(int index, T item)
        {
            if (index < 0 || index > Count) return;
            EnsureCapacity(Count + 1);
            for (int i = Count; i > index; i--)
                _items[i] = _items[i - 1];
            _items[index] = item;
            Count++;
        }

        public void InsertRange(int index, T[] items)
        {
            if (index < 0 || index > Count) return;
            EnsureCapacity(Count + items.Length);
            for (int i = Count - 1; i >= index; i--)
                _items[i + items.Length] = _items[i];
            for (int i = 0; i < items.Length; i++)
                _items[index + i] = items[i];
            Count += items.Length;
        }

        public bool Remove(T item)
        {
            int index = IndexOf(item);
            if (index == -1) return false;
            RemoveAt(index);
            return true;
        }

        public void RemoveAt(int index)
        {
            if (index < 0 || index >= Count) return;
            for (int i = index; i < Count - 1; i++)
                _items[i] = _items[i + 1];
            Count--;
        }

        public void Clear() => Count = 0;

        private int IndexOf(T item)
        {
            for (int i = 0; i < Count; i++)
                if (Equals(_items[i], item))
                    return i;
            return -1;
        }

        public void PrintAll()
        {
            Console.Write("[ ");
            for (int i = 0; i < Count; i++)
            {
                Console.Write(_items[i]);
                if (i < Count - 1) Console.Write(", ");
            }
            Console.WriteLine(" ]");
        }
    }
}
