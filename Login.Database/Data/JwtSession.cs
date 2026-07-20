using System.Collections.Generic;

namespace Login.Database.Data;

public partial class JwtSession
{
    public long Id { get; set; }

    public long UserId { get; set; }

    public string JwtToken { get; set; } = null!;

    public long EncryptionKeyId { get; set; }

    public DateTime IssuedAt { get; set; }

    public DateTime ExpiresAt { get; set; }

    public bool Revoked { get; set; }

    public virtual EncryptionKey EncryptionKey { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
