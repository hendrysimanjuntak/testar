namespace ARSystem.API.Recurring.Middleware
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
    public class SubAreaAttribute : Attribute
    {
        public string Name { get; }

        public SubAreaAttribute(string name)
        {
            Name = name;
        }
    }
}
