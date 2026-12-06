using System;
using System.Collections.Generic;

namespace EventApp
{
    public class Journal
    {
        private List<JournalEntry> entries = new List<JournalEntry>();

        public void CollectionCountChanged(object source, CollectionHandlerEventArgs args)
        {
            entries.Add(new JournalEntry(args.NameCollection,
                args.ChangeCollection, args.ChangedObject.ToString()));
        }

        public void CollectionReferenceChanged(object source, CollectionHandlerEventArgs args)
        {
            entries.Add(new JournalEntry(args.NameCollection,
                args.ChangeCollection, args.ChangedObject.ToString()));
        }

        public void Show()
        {
            if (entries.Count == 0)
            {
                Console.WriteLine("Журнал пуст.");
                return;
            }

            foreach (JournalEntry entry in entries)
                Console.WriteLine(entry);
        }
    }
}
