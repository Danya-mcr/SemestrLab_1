using Core;
using Dao.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository
{
    public class TRELATIONRepository : CRUDRelationRepository<trelation>
    {
        public TRELATIONRepository(AbstractContext<trelation> cntxt) : base(cntxt) { }
    }
}
