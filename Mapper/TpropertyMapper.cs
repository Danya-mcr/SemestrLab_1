using Blo;
using Dao.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mapper
{
    public class TpropertyMapper
    {
        public TpropertyBlo ToTpropertyBlo(tproperty property)
        {
            var prop = new TpropertyBlo(property.Id, property.Name, property.Value, property.GroupId);
            return prop;
        }

        public tproperty FromTpropertyBlo(TpropertyBlo property) {
            tproperty prop = new tproperty(property.id, property.name, property.value, property.groupId);
            return prop;
        }
    }
}
