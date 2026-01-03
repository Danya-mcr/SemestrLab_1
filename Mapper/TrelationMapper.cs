using Blo;
using Dao.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mapper
{
    public class TrelationMapper
    {
        public TrelationBlo ToTrelationBlo(trelation relation)
        {
            var rel = new TrelationBlo(relation.ParentId, relation.ChildId);
            return rel;
        }

        public trelation FromTrelationBlo(TrelationBlo relation)
        {
            trelation rel = new trelation(relation.parentId, relation.childId);
            return rel;
        }
    }
}
