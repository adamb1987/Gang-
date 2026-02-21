using System;

namespace Game.Domain.Models
{
    public class RefreshToken
    {
        public Guid Id { get; set; }
        public string Token { get; set; } = string.Empty;
        public Guid PlayerId { get; set; }
        public DateTime ExpiresUtc { get; set; }
        public bool Revoked { get; set; }
    }
}
