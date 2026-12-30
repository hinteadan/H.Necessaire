using System;

namespace H.Necessaire.Runtime.UI.Security
{
    public sealed class HUISecurityContext : EphemeralTypeBase, IStringIdentity
    {
        static readonly TimeSpan defaultValidity = TimeSpan.FromMinutes(59);
        public const string DefaultID = "DefaultPersistedSecurityContext";
        public HUISecurityContext(string encryptedSecurityContext, DateTime? accessTokenGeneratedAt, TimeSpan? accessTokenValidFor)
        {
            DoNotExpire();
            EncryptedSecurityContext = encryptedSecurityContext;
            ActiveAsOf(accessTokenGeneratedAt ?? DateTime.UtcNow);
            ExpireIn(accessTokenValidFor ?? defaultValidity);
        }
        public HUISecurityContext() : this(null, null, null) { }

        public string ID { get; set; } = DefaultID;
        public string EncryptedSecurityContext { get; set; }
    }
}
