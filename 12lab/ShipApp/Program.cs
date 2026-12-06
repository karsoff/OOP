using System;
using System.Collections;
using System.Collections.Generic;
using ShipLibrary;

namespace PracticalWork12
{
    class DoubleNode
    {
        public Ship Data;
        public DoubleNode Next;
        public DoubleNode Previous;

        public DoubleNode(Ship data) { Data = data; }
    }

    class DoublyList
    {
        private DoubleNode head;
        private DoubleNode tail;
        public int Count { get; private set; }

        public void AddLast(Ship ship)
        {
            DoubleNode node = new DoubleNode(ship);
            if (head == null) head = tail = node;
            else
            {
                tail.Next = node;
                node.Previous = tail;
                tail = node;
            }
            Count++;
        }

        public bool Insert(int number, Ship ship)
        {
            if (number < 1 || number > Count + 1) return false;
            if (number == Count + 1) { AddLast(ship); return true; }

            DoubleNode current = head;
            for (int i = 1; i < number; i++) current = current.Next;
            DoubleNode node = new DoubleNode(ship);
            node.Next = current;
            node.Previous = current.Previous;
            if (current.Previous == null) head = node;
            else current.Previous.Next = node;
            current.Previous = node;
            Count++;
            return true;
        }

        public void Print()
        {
            if (head == null) { Console.WriteLine("Список пуст."); return; }
            int i = 1;
            for (DoubleNode p = head; p != null; p = p.Next)
            {
                Console.Write(i + ". ");
                p.Data.Show();
                i++;
            }
        }

        public void Clear()
        {
            DoubleNode p = head;
            while (p != null)
            {
                DoubleNode next = p.Next;
                p.Next = null;
                p.Previous = null;
                p = next;
            }
            head = tail = null;
            Count = 0;
        }
    }

    class TreeNode
    {
        public Ship Data;
        public TreeNode Left;
        public TreeNode Right;
        public TreeNode(Ship data) { Data = data; }
    }

    class ShipTree
    {
        private TreeNode root;

        public void BuildBalanced(List<Ship> ships)
        {
            ships.Sort((a, b) => a.Displacement.CompareTo(b.Displacement));
            root = Build(ships, 0, ships.Count - 1);
        }

        private TreeNode Build(List<Ship> ships, int left, int right)
        {
            if (left > right) return null;
            int middle = (left + right) / 2;
            TreeNode node = new TreeNode(ships[middle]);
            node.Left = Build(ships, left, middle - 1);
            node.Right = Build(ships, middle + 1, right);
            return node;
        }

        public Ship FindMinimum()
        {
            if (root == null) return null;
            TreeNode p = root;
            while (p.Left != null) p = p.Left;
            return p.Data;
        }

        public void Print()
        {
            if (root == null) { Console.WriteLine("Дерево пустое."); return; }
            Print(root, 0);
        }

        private void Print(TreeNode node, int level)
        {
            if (node == null) return;
            Print(node.Right, level + 1);
            Console.WriteLine(new string(' ', level * 4) + node.Data.Name + " (" + node.Data.Displacement + " т)");
            Print(node.Left, level + 1);
        }

        public void ConvertToSearchTree()
        {
            List<Ship> items = new List<Ship>();
            InOrder(root, items);
            root = null;
            foreach (Ship ship in items) AddToSearchTree(ship);
        }

        private void InOrder(TreeNode node, List<Ship> items)
        {
            if (node == null) return;
            InOrder(node.Left, items);
            items.Add(node.Data);
            InOrder(node.Right, items);
        }

        private void AddToSearchTree(Ship ship)
        {
            TreeNode node = new TreeNode(ship);
            if (root == null) { root = node; return; }
            TreeNode p = root;
            while (true)
            {
                if (ship.Displacement < p.Data.Displacement)
                {
                    if (p.Left == null) { p.Left = node; return; }
                    p = p.Left;
                }
                else
                {
                    if (p.Right == null) { p.Right = node; return; }
                    p = p.Right;
                }
            }
        }

        public void Clear() { root = null; }
    }

    class HashNode
    {
        public string Key;
        public Ship Value;
        public HashNode Next;
        public HashNode(string key, Ship value) { Key = key; Value = value; }
    }

    class ShipHashTable
    {
        private HashNode[] table;
        public ShipHashTable(int size = 7) { table = new HashNode[size]; }

        private int GetIndex(string key)
        {
            int hash = 0;
            foreach (char c in key) hash += c;
            return hash % table.Length;
        }

        public bool Add(Ship ship)
        {
            if (ship == null || string.IsNullOrWhiteSpace(ship.Name)) return false;
            string key = ship.Name;
            int index = GetIndex(key);
            HashNode p = table[index];
            while (p != null)
            {
                if (p.Key.Equals(key, StringComparison.OrdinalIgnoreCase)) return false;
                p = p.Next;
            }
            HashNode node = new HashNode(key, ship);
            node.Next = table[index];
            table[index] = node;
            return true;
        }

        public Ship Find(string key)
        {
            if (string.IsNullOrWhiteSpace(key)) return null;
            for (HashNode p = table[GetIndex(key)]; p != null; p = p.Next)
                if (p.Key.Equals(key, StringComparison.OrdinalIgnoreCase)) return p.Value;
            return null;
        }

        public bool Remove(string key)
        {
            if (string.IsNullOrWhiteSpace(key)) return false;
            int index = GetIndex(key);
            HashNode p = table[index];
            HashNode previous = null;
            while (p != null)
            {
                if (p.Key.Equals(key, StringComparison.OrdinalIgnoreCase))
                {
                    if (previous == null) table[index] = p.Next;
                    else previous.Next = p.Next;
                    return true;
                }
                previous = p;
                p = p.Next;
            }
            return false;
        }

        public void Print()
        {
            for (int i = 0; i < table.Length; i++)
            {
                Console.Write(i + ": ");
                HashNode p = table[i];
                while (p != null)
                {
                    Console.Write(p.Key + " -> ");
                    p = p.Next;
                }
                Console.WriteLine("null");
            }
        }

        public void Clear() { table = new HashNode[table.Length]; }
    }

    // Собственная коллекция: стек на основе двунаправленного списка.
    class ShipStack : ICollection<Ship>, ICollection, IEnumerable<Ship>
    {
        private DoubleNode top;
        public int Count { get; private set; }
        public bool IsReadOnly { get { return false; } }
        private int capacity;

        public ShipStack() : this(4) { }
        public ShipStack(int capacity)
        {
            if (capacity < 1) throw new ArgumentException("Емкость должна быть положительной.");
            this.capacity = capacity;
        }
        public ShipStack(ShipStack other) : this(other == null ? 4 : other.capacity)
        {
            if (other != null)
            {
                List<Ship> items = new List<Ship>(other);
                items.Reverse();
                foreach (Ship ship in items) Add((Ship)ship.Clone());
            }
        }

        public void Add(Ship item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));
            if (Count == capacity) capacity *= 2;
            DoubleNode node = new DoubleNode(item);
            node.Next = top;
            if (top != null) top.Previous = node;
            top = node;
            Count++;
        }

        public void AddRange(IEnumerable<Ship> items)
        {
            foreach (Ship ship in items) Add(ship);
        }

        public Ship Pop()
        {
            if (top == null) return null;
            Ship result = top.Data;
            top = top.Next;
            if (top != null) top.Previous = null;
            Count--;
            return result;
        }

        public bool Remove(Ship item)
        {
            for (DoubleNode p = top; p != null; p = p.Next)
            {
                if (ReferenceEquals(p.Data, item) || p.Data.Equals(item))
                {
                    if (p.Previous == null) top = p.Next;
                    else p.Previous.Next = p.Next;
                    if (p.Next != null) p.Next.Previous = p.Previous;
                    Count--;
                    return true;
                }
            }
            return false;
        }

        public bool Contains(Ship item)
        {
            foreach (Ship ship in this)
                if (ship.Equals(item)) return true;
            return false;
        }

        public Ship FindByName(string name)
        {
            foreach (Ship ship in this)
                if (ship.Name.Equals(name, StringComparison.OrdinalIgnoreCase)) return ship;
            return null;
        }

        public ShipStack DeepClone() { return new ShipStack(this); }
        public ShipStack ShallowCopy()
        {
            ShipStack copy = new ShipStack(capacity);
            List<Ship> items = new List<Ship>(this);
            items.Reverse();
            copy.AddRange(items);
            return copy;
        }

        public void Clear()
        {
            top = null;
            Count = 0;
        }

        public void CopyTo(Ship[] array, int arrayIndex)
        {
            if (array == null) throw new ArgumentNullException(nameof(array));
            foreach (Ship ship in this) array[arrayIndex++] = ship;
        }

        bool ICollection.IsSynchronized { get { return false; } }
        object ICollection.SyncRoot { get { return this; } }
        void ICollection.CopyTo(Array array, int index)
        {
            if (array == null) throw new ArgumentNullException(nameof(array));
            foreach (Ship ship in this) array.SetValue(ship, index++);
        }

        public IEnumerator<Ship> GetEnumerator()
        {
            for (DoubleNode p = top; p != null; p = p.Next) yield return p.Data;
        }
        IEnumerator IEnumerable.GetEnumerator() { return GetEnumerator(); }
    }

    class Program
    {
        static readonly Random random = new Random();
        static List<Ship> CreateShips(int count)
        {
            List<Ship> ships = new List<Ship>();
            for (int i = 0; i < count; i++)
            {
                Ship ship;
                switch (random.Next(3))
                {
                    case 0: ship = new Steamboat(); break;
                    case 1: ship = new Sailboat(); break;
                    default: ship = new Corvette(); break;
                }
                ship.RandomInit();
                ships.Add(ship);
            }
            return ships;
        }

        static int ReadInt(string message, int min = 0)
        {
            int value;
            Console.Write(message);
            while (!int.TryParse(Console.ReadLine(), out value) || value < min)
                Console.Write("Неверный ввод. Повторите: ");
            return value;
        }

        static string ReadText(string message)
        {
            Console.Write(message);
            string value = Console.ReadLine();
            while (string.IsNullOrWhiteSpace(value))
            {
                Console.Write("Строка не должна быть пустой. Повторите: ");
                value = Console.ReadLine();
            }
            return value.Trim();
        }

        static Ship CreateOneShip()
        {
            Console.WriteLine("1. Пароход  2. Парусник  3. Корвет");
            int type = ReadInt("Выберите тип: ", 1);
            Ship ship;
            if (type == 1) ship = new Steamboat();
            else if (type == 2) ship = new Sailboat();
            else ship = new Corvette();
            ship.Init();
            return ship;
        }

        static void ListMenu()
        {
            DoublyList list = new DoublyList();
            foreach (Ship ship in CreateShips(5)) list.AddLast(ship);
            bool back = false;
            while (!back)
            {
                Console.WriteLine("\nДВУНАПРАВЛЕННЫЙ СПИСОК");
                Console.WriteLine("1. Показать список  2. Добавить элемент по номеру  3. Очистить  0. Назад");
                int choice = ReadInt("Выбор: ");
                switch (choice)
                {
                    case 1: list.Print(); break;
                    case 2:
                        int number = ReadInt("Номер позиции: ", 1);
                        Ship ship = CreateOneShip();
                        Console.WriteLine(list.Insert(number, ship) ? "Элемент добавлен." : "Такой позиции нет.");
                        break;
                    case 3: list.Clear(); Console.WriteLine("Список очищен."); break;
                    case 0: list.Clear(); back = true; break;
                    default: Console.WriteLine("Нет такого пункта."); break;
                }
            }
        }

        static void TreeMenu()
        {
            List<Ship> ships = CreateShips(7);
            ShipTree tree = new ShipTree();
            tree.BuildBalanced(ships);
            bool back = false;
            while (!back)
            {
                Console.WriteLine("\nБИНАРНОЕ ДЕРЕВО");
                Console.WriteLine("1. Показать дерево  2. Найти минимальное водоизмещение  3. Преобразовать в дерево поиска  0. Назад");
                int choice = ReadInt("Выбор: ");
                switch (choice)
                {
                    case 1: tree.Print(); break;
                    case 2:
                        Ship min = tree.FindMinimum();
                        if (min == null) Console.WriteLine("Дерево пустое.");
                        else { Console.WriteLine("Минимальный элемент:"); min.Show(); }
                        break;
                    case 3: tree.ConvertToSearchTree(); Console.WriteLine("Дерево преобразовано."); break;
                    case 0: tree.Clear(); back = true; break;
                    default: Console.WriteLine("Нет такого пункта."); break;
                }
            }
        }

        static void HashMenu()
        {
            ShipHashTable hash = new ShipHashTable();
            foreach (Ship ship in CreateShips(8)) hash.Add(ship);
            bool back = false;
            while (!back)
            {
                Console.WriteLine("\nХЕШ-ТАБЛИЦА (МЕТОД ЦЕПОЧЕК)");
                Console.WriteLine("1. Показать таблицу  2. Найти по названию  3. Удалить по названию  4. Добавить корабль  0. Назад");
                int choice = ReadInt("Выбор: ");
                switch (choice)
                {
                    case 1: hash.Print(); break;
                    case 2:
                        Ship found = hash.Find(ReadText("Название корабля: "));
                        if (found == null) Console.WriteLine("Элемент не найден."); else found.Show();
                        break;
                    case 3:
                        Console.WriteLine(hash.Remove(ReadText("Название для удаления: ")) ? "Элемент удален." : "Элемент не найден.");
                        break;
                    case 4:
                        Console.WriteLine(hash.Add(CreateOneShip()) ? "Элемент добавлен." : "Корабль с таким названием уже есть.");
                        break;
                    case 0: hash.Clear(); back = true; break;
                    default: Console.WriteLine("Нет такого пункта."); break;
                }
            }
        }

        static void StackMenu()
        {
            ShipStack stack = new ShipStack(3);
            stack.AddRange(CreateShips(3));
            bool back = false;
            while (!back)
            {
                Console.WriteLine("\nСОБСТВЕННАЯ КОЛЛЕКЦИЯ: СТЕК");
                Console.WriteLine("1. Показать (foreach)  2. Добавить  3. Извлечь верхний  4. Найти по названию");
                Console.WriteLine("5. Удалить объект  6. Глубокая копия  7. Поверхностная копия  8. Очистить  0. Назад");
                int choice = ReadInt("Выбор: ");
                switch (choice)
                {
                    case 1:
                        if (stack.Count == 0) Console.WriteLine("Стек пуст.");
                        foreach (Ship ship in stack) ship.Show();
                        break;
                    case 2: stack.Add(CreateOneShip()); Console.WriteLine("Добавлено."); break;
                    case 3:
                        Ship popped = stack.Pop();
                        if (popped == null) Console.WriteLine("Стек пуст."); else popped.Show();
                        break;
                    case 4:
                        Ship item = stack.FindByName(ReadText("Название: "));
                        if (item == null) Console.WriteLine("Не найдено."); else item.Show();
                        break;
                    case 5:
                        string name = ReadText("Название удаляемого корабля: ");
                        Ship remove = stack.FindByName(name);
                        Console.WriteLine(remove != null && stack.Remove(remove) ? "Удалено." : "Не найдено.");
                        break;
                    case 6:
                        ShipStack deep = stack.DeepClone();
                        Console.WriteLine("Глубокая копия создана. Элементов: " + deep.Count);
                        foreach (Ship ship in deep) ship.Show();
                        break;
                    case 7:
                        ShipStack shallow = stack.ShallowCopy();
                        Console.WriteLine("Поверхностная копия создана. Элементов: " + shallow.Count);
                        foreach (Ship ship in shallow) ship.Show();
                        break;
                    case 8: stack.Clear(); Console.WriteLine("Стек очищен."); break;
                    case 0: stack.Clear(); back = true; break;
                    default: Console.WriteLine("Нет такого пункта."); break;
                }
            }
        }

        static void Main()
        {
            bool exit = false;
            while (!exit)
            {
                Console.WriteLine("1. Двунаправленный список");
                Console.WriteLine("2. Бинарное дерево");
                Console.WriteLine("3. Хеш-таблица");
                Console.WriteLine("4. Собственная коллекция (стек)");
                Console.WriteLine("0. Выход");
                int choice = ReadInt("Выбор: ");
                switch (choice)
                {
                    case 1: ListMenu(); break;
                    case 2: TreeMenu(); break;
                    case 3: HashMenu(); break;
                    case 4: StackMenu(); break;
                    case 0: exit = true; break;
                    default: Console.WriteLine("Нет такого пункта."); break;
                }
            }
        }
    }
}
