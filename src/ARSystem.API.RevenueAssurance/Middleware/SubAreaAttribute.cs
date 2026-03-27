namespace ARSystem.API.RevenueAssurance.Middleware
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
