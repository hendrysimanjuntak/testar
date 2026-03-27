using System.ComponentModel.DataAnnotations;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    public class mstDocumentCounter
    {
        [Key]
        public int ID { get; set; }
        public string CounterKey { get; set; }
        public long LastValue { get; set; }
        public DateTime? LastUpdated { get; set; }
    }
}
