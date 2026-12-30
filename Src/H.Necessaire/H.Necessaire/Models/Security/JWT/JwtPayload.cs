using System;
using System.Runtime.Serialization;

namespace H.Necessaire
{
    [DataContract]
    public class JwtPayload : IGuidIdentity
    {
        [DataMember(Name = "jti")] public Guid ID { get; set; } = Guid.NewGuid();

        [DataMember(Name = "iss")] public string Issuer { get; set; } = "H.Necessaire";

        [DataMember(Name = "sub")] public Guid UserID { get; set; }

        [DataMember(Name = "aud")] public string Audience { get; set; } = "H.Necessaire Consumer";

        [DataMember(Name = "ValidUntil")] public DateTime? ValidUntil { get; set; }
        [DataMember(Name = "exp")] public long? EXP => ValidUntil?.ToUnixTimestampInSeconds();

        [DataMember(Name = "ValidFrom")] public DateTime? ValidFrom { get; set; }
        [DataMember(Name = "nbf")] public long? NBF => ValidFrom?.ToUnixTimestampInSeconds();

        [DataMember(Name = "IssuedAt")] public DateTime? IssuedAt { get; set; } = DateTime.UtcNow;
        [DataMember(Name = "iat")] public long? IAT => IssuedAt?.ToUnixTimestampInSeconds();
    }
}
