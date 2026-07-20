namespace Login.Domain.Models
{
    public class EncryptedEnvelope
    {
        public string Payload { get; set; } 
        public string Iv { get; set; }    
    }
}