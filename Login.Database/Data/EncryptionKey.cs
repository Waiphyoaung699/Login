using System.Collections.Generic;

namespace Login.Database.Data;

public partial class EncryptionKey
{
    public long Id { get; set; }

    public long? UserId { get; set; }

    public string SessionId { get; set; } = null!;

    public string EncryptionKey1 { get; set; } = null!;

    public string Iv { get; set; } = null!;

    public string KeyType { get; set; } = null!;

    public string? JwtTokenHash { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? ExpiresAt { get; set; }

    public bool IsActive { get; set; }

    public virtual ICollection<JwtSession> JwtSessions { get; set; } = new List<JwtSession>();

    public virtual User? User { get; set; }
}
