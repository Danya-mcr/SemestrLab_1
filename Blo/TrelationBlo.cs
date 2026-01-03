using Microsoft.EntityFrameworkCore.Query;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blo
{
    public class TrelationBlo
    {
        private long ParentId;

        public long parentId
        {
            get => ParentId;
            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException("Значение не может быть равно null");
                }
                else if (value < 1)
                {
                    throw new ArgumentNullException("Значение не может быть отрицательным");
                }

                ParentId = value;
            }
        }

        private long ChildId;

        public long childId
        {
            get => ChildId;
            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException("Значение не может быть равно null");
                }
                else if (value < 1)
                {
                    throw new ArgumentNullException("Значение не может быть отрицательным");
                }

               ChildId = value;
            }
        }

        public TrelationBlo(long parentId, long childId)
        {
            this.parentId = parentId;
            this.childId = childId;
        }
    }
}
