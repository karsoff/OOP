using System;

namespace EventApp
{
    public class CollectionHandlerEventArgs : EventArgs
    {
        public string NameCollection { get; set; }
        public string ChangeCollection { get; set; }
        public object ChangedObject { get; set; }

        public CollectionHandlerEventArgs(string name, string change, object obj)
        {
            NameCollection = name;
            ChangeCollection = change;
            ChangedObject = obj;
        }

        public override string ToString()
        {
            return "Коллекция: " + NameCollection +
                   "; изменение: " + ChangeCollection +
                   "; объект: " + ChangedObject;
        }
    }

    public delegate void CollectionHandler(object source, CollectionHandlerEventArgs args);
}
