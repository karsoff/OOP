using System;
using ShipLibrary;

namespace EventApp
{
    // Коллекция, которая сообщает подписчикам об изменениях.
    public class MyNewCollection<T> : MyCollection<T> where T : Ship
    {
        public string Name { get; set; }

        public event CollectionHandler CollectionCountChanged;
        public event CollectionHandler CollectionReferenceChanged;

        public MyNewCollection(string name)
        {
            Name = name;
        }

        protected virtual void OnCollectionCountChanged(object source,
            CollectionHandlerEventArgs args)
        {
            CollectionCountChanged?.Invoke(source, args);
        }

        protected virtual void OnCollectionReferenceChanged(object source,
            CollectionHandlerEventArgs args)
        {
            CollectionReferenceChanged?.Invoke(source, args);
        }

        public override void AddDefaults()
        {
            for (int i = 0; i < 5; i++)
            {
                T item = CreateRandomItem();
                items.Add(item);
                OnCollectionCountChanged(this,
                    new CollectionHandlerEventArgs(Name, "Добавлен элемент", item));
            }
        }

        public override void Add(object[] objects)
        {
            foreach (object obj in objects)
            {
                if (!(obj is T))
                    throw new ArgumentException("Элемент имеет неподходящий тип.");

                T item = (T)obj;
                items.Add(item);
                OnCollectionCountChanged(this,
                    new CollectionHandlerEventArgs(Name, "Добавлен элемент", item));
            }
        }

        public override bool Remove(int index)
        {
            if (index < 0 || index >= items.Count)
                return false;

            T removed = items[index];
            items.RemoveAt(index);

            OnCollectionCountChanged(this,
                new CollectionHandlerEventArgs(Name, "Удалён элемент", removed));

            return true;
        }

        public override T this[int index]
        {
            get { return base[index]; }
            set
            {
                T oldItem = base[index];
                base[index] = value;

                OnCollectionReferenceChanged(this,
                    new CollectionHandlerEventArgs(Name, "Элемент заменён", value));
            }
        }
    }
}
