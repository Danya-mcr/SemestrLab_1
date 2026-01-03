using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using static Dao.Entities.tgroup;

namespace Dao.Entities
{
    [Table("trelation")]
    public class trelation
    {
        public trelation() { }

        public trelation(long parentId, long childId)
        {
            ParentId = parentId;
            ChildId = childId;
        }

        [Key]
        [Column("id_parent")]
        public long ParentId { get; set; }

        [Key]
        [Column("id_child")]
        public long ChildId { get; set; }

        [ForeignKey("ParentId")]
        public virtual tgroup Parent { get; set; }

        [ForeignKey("ChildId")]
        public virtual tgroup Child { get; set; }

    }
}
