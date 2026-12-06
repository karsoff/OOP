namespace EventApp
{
    public class JournalEntry
    {
        public string NameCollection { get; set; }
        public string ChangeCollection { get; set; }
        public string ObjectInfo { get; set; }

        public JournalEntry(string name, string change, string objectInfo)
        {
            NameCollection = name;
            ChangeCollection = change;
            ObjectInfo = objectInfo;
        }

        public override string ToString()
        {
            return "Коллекция: " + NameCollection +
                   "; изменение: " + ChangeCollection +
                   "; данные объекта: " + ObjectInfo;
        }
    }
}
