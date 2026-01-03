using Blo;
using Dao;
using Dao.Entities;
namespace Mapper
{
    public class TgroupMapper
    {
        public TgroupBlo ToTgoupBlo(tgroup tgroup)
        {
            var blo = new TgroupBlo(tgroup.Id, tgroup.Name);
            return blo;
        }

        public tgroup FromTgroupBlo(TgroupBlo tg)
        {
            tgroup group = new tgroup(tg.id, tg.name);
            return group;
        }
    }
}
