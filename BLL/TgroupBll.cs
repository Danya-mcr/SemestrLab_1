using Microsoft.Extensions.Logging;
using Core;
using Blo;
using Dao.Entities;
using Mapper;


namespace BLL
{
    public class TgroupBll
    {
        private readonly ILogger<TgroupBll> logger;
        private readonly IRepository<tgroup> repository;
        private readonly TgroupMapper mapper;

        public TgroupBll(ILogger<TgroupBll> logger, IRepository<tgroup> repository, TgroupMapper mapper)
        {
            this.logger = logger;
            this.repository = repository;
            this.mapper = mapper;
        }

        public bool POST(TgroupBlo group)
        {
            try
            {
                if (group == null)
                {
                    logger.LogError($"Group==null");
                    throw new ArgumentNullException("Group==null");
                }

                repository.Create(mapper.FromTgroupBlo(group));
                logger.LogInformation($"Группа успешно создана");
                return true;
            }
            catch (Exception ex)
            {
                logger.LogWarning($"Ошибка при создании группы: ", ex);
                return false;
            }
        }

        public List<TgroupBlo> GET()
        {
            try
            {
                var result = repository.ReadAll();
                var groupList = new List<TgroupBlo>();

                foreach (var item in result) {
                    groupList.Add(mapper.ToTgoupBlo(item));
                }

                logger.LogInformation($"Данные успешно отправлены");
                return groupList;
            }
            catch (Exception ex)
            {
                logger.LogWarning($"Ошибка при отправке данных: ", ex);
                return new List<TgroupBlo>();
            }
        }

        public TgroupBlo GET(long id)
        {
            try
            {
                if (id == null)
                {
                    logger.LogError($"id=null");
                    throw new ArgumentNullException("id==null");
                }
                var result = repository.ReadById(id);
                if (result == null)
                {
                    logger.LogError($"Группа с id={id} не найден");
                    return null;
                }
                logger.LogInformation($"Данные успешно отправлены");
                return mapper.ToTgoupBlo(result);
            }
            catch (Exception ex)
            {
                logger.LogWarning($"Ошибка при отправке данных: ", ex);
                return null;
            }
        }

        public TgroupBlo GETLast()
        {
            try
            {
                var result = repository.ReadLast();

                if (result == null)
                {
                    logger.LogError($"Ошибка при получении группы");
                    return null;
                }

                logger.LogInformation($"Данные успешно отправлены");
                return mapper.ToTgoupBlo(result);
            }
            catch (Exception ex)
            {
                logger.LogWarning($"Ошибка при отправке данных: ", ex);
                return null;
            }
        }

        public bool PUT(TgroupBlo group)
        {
            try
            {
                if (group == null)
                {
                    logger.LogError($"group==null");
                    throw new ArgumentNullException("group==null");
                }

                if (GET(group.id) == null)
                {
                    logger.LogError($"Группа не найден");
                    return false;
                }
                repository.Update(mapper.FromTgroupBlo(group));
                logger.LogInformation($"Данные успешно изменены");
                return true;
            }
            catch (Exception ex)
            {
                logger.LogWarning($"Ошибка при изменении данных: ", ex);
                return false;
            }
        }

        public bool DELETE(long id)
        {
            try
            {
                if (id == null)
                {
                    logger.LogError($"id==null");
                    throw new ArgumentNullException("id==null");
                }
                if (GET(id) == null)
                {
                    logger.LogError($"Группа с id={id} не найден");
                    return false;
                }
                repository.Delete(id);
                logger.LogInformation($"Группа успешно удалён");
                return true;
            }
            catch (Exception ex)
            {
                logger.LogError($"Ошибка при удалении группы: ", ex);
                return false;
            }
        }

    }
}
