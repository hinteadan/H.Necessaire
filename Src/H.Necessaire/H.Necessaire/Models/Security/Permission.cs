using System;

namespace H.Necessaire
{
    public class Permission : IGuidIdentity
    {
        public Guid ID { get; set; } = Guid.NewGuid();
        public string IDTag { get; set; }
        public string DisplayName { get; set; }
        public PermissionLevel Level { get; set; } = PermissionLevel.Locked;
    }
}
