using System;
using System.Linq;
using System.Reflection;

namespace H.Necessaire
{
    public static class WellKnownPermissionIDTag
    {
        public static readonly TaggedValue<string> Analytics = "Analytics";
        public static readonly TaggedValue<string> Permissions = "Permissions";
        public static readonly TaggedValue<string> Roles = "Roles";
        public static readonly TaggedValue<string> Users = "Users";

        public static TaggedValue<string>[] All => all.Value;

        static readonly Lazy<TaggedValue<string>[]> all = new Lazy<TaggedValue<string>[]>(GetAll);
        static TaggedValue<string>[] GetAll()
        {
            TaggedValue<string>[] permissions = typeof(WellKnownPermissionIDTag)
                .GetFields(BindingFlags.Public | BindingFlags.Static)
                .Where(f => f.FieldType == typeof(TaggedValue<string>))
                .Select(f => (TaggedValue<string>)f.GetValue(null))
                .ToArray();
            return permissions;
        }
    }
}
