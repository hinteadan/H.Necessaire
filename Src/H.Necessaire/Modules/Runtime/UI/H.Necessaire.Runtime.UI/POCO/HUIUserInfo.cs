using System;
using System.Linq;

namespace H.Necessaire.Runtime.UI.POCO
{
    public class HUIUserInfo : IEquatable<HUIUserInfo>
    {
        public string DisplayName { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string RoleDisplayLabel { get; set; }

        public static implicit operator HUIUserInfo(SecurityContext securityContext)
            => (securityContext?.User).MorphIfNotNull(x => new HUIUserInfo { 
                DisplayName = x.DisplayName,
                Username = x.Username,
                Email = x.Email,
                RoleDisplayLabel = 
                    securityContext.User.IsIronMan() 
                    ? "IronMan" 
                    : securityContext.Roles.IsEmpty()
                    ? null
                    : string.Join(", ", securityContext.Roles.Select(r => r.Name)).EllipsizeIfNecessary()
                    ,
            });

        public bool Equals(HUIUserInfo other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;
            if (GetType() != other.GetType()) return false;

            return string.Equals(DisplayName, other.DisplayName, StringComparison.Ordinal)
                && string.Equals(Username, other.Username, StringComparison.Ordinal)
                && string.Equals(Email, other.Email, StringComparison.Ordinal)
                && string.Equals(RoleDisplayLabel, other.RoleDisplayLabel, StringComparison.Ordinal);
        }

        public override bool Equals(object obj) => Equals(obj as HUIUserInfo);

        public override int GetHashCode()
            => (DisplayName, Username, Email, RoleDisplayLabel).GetHashCode();

        public static bool operator ==(HUIUserInfo left, HUIUserInfo right)
            => left is null ? right is null : left.Equals(right);

        public static bool operator !=(HUIUserInfo left, HUIUserInfo right)
            => !(left == right);
    }
}
