using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blo
{
    public class TpropertyBlo
    {
        private long Id;
        public long id
        {
            get => Id;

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

                Id = value;
            }
        }

        private string Name;

        public string name
        {
            get => Name;
            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException("Значение не может быть равно null");
                }

                Name = value;
            }
        }

        private string Value;
        public string value
        {
            get => Value;
            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException("Значение не может быть равно null");
                } else if (value.Length > 255)
                {
                    throw new ArgumentNullException("Значение должно быть меньше 255");
                }

                Value = value;
            }
        }

        private int GroupId;
        public int groupId
        {
            get => GroupId;
            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException("Значение не может быть равно null");
                }

                GroupId = value;
            }
        }

        public TpropertyBlo(long id, string name, string value, int groupId) { 
            this.id = id;
            this.name = name;
            this.value = value;
            this.groupId = groupId;
        }
    }
}
