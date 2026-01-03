using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.RegularExpressions;

namespace Dao.Entities
{
    [Table("tproperty")]
    public class tproperty : IPrimary
    {
        public tproperty() { }

        public tproperty(long id, string name, string value, int groupId)
        {
            Id = id;
            Name = name;
            Value = value;
            GroupId = groupId;
        }
        
        [Key]
        [Column("id")]
        public long Id { get; set; }

        [Column("name")]
        [Required]
        [MaxLength(255)]
        public string Name { get; set; }

        [Column("value")]
        [MaxLength(255)]
        public string Value { get; set; }

        [Column("group_id")]
        [ForeignKey("TGROUP")]
        public int GroupId { get; set; }

    }
}
