using Core;
namespace Blo
{
    public class TgroupBlo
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
                } else if (value < 1)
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

        public TgroupBlo(long id, string name)
        {
            this.id = id;
            this.name = name;
        }
    }
}
