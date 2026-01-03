using System.Collections.Generic;
using System.Text.RegularExpressions;
using Core;
using Dao.Entities;
using Repository;

namespace Repository
{
    public class TPROPERTYRepository : CRUDRepository<tproperty>
    {
        public TPROPERTYRepository(AbstractContext<tproperty> cntxt) : base(cntxt) { }
    }
}
