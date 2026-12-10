using System;

namespace PR2_Service
{
    // создание массива данных для последующей записи в логи
    public class SaveStack<T>
    {
        private T[] _items;
        private int _head;
        private int _tail;
        private int _count;

        public SaveStack(int capacity = 100)
        {
            if (capacity <= 0) throw new ArgumentException("размер должен быть больше 0");

            _items = new T[capacity];
            _head = 0;
            _tail = 0;
            _count = 0;

        }

        public int Count => _count;

        public void Enqueue(T item)
        {
            if (_count == _items.Length)
                Resize(_items.Length * 2);

            _items[_tail] = item;
            _tail = (_tail + 1) % _items.Length;
            _count++;

        }

        public T Dequeue()
        {
            if (_count == 0) throw new InvalidOperationException("Очередь пуста");

            T item = _items[_head];
            _items[_head] = default(T);
            _head = (_head + 1) % _items.Length;
            _count--;

            return item;
        }

        private void Resize(int newCapacity)
        {
            T[] newArray = new T[newCapacity];
            for (int i = 0; i < _count; i++)
            {
                newArray[i] = _items[(_head + i) % _items.Length];
            }

            _items = newArray;
            _head = 0;
            _tail = _count;
        }
    }
}
