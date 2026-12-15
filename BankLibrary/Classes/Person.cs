namespace BankLibrary
{
    public class Person
    {
        public string Name { get; set; }
        public string Hobby { get; set; }
        public string Keyword { get; set; }
        public string Reaction { get; set; }

        public Person(string name, string hobby, string keyword, string reaction)
        {
            Name = name;
            Hobby = hobby;
            Keyword = keyword;
            Reaction = reaction;
        }

        public bool ReactTo(string eventName)
        {
            if (eventName.Contains(Keyword, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine(Name + ": " + Reaction);
                return true;
            }

            return false;
        }
    }
}
