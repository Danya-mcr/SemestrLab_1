using Microsoft.Extensions.Logging;
using Core;
using Blo;
using Dao.Entities;
using Mapper;

namespace BLL
{
    public class TpropertyBll
    {
        private readonly ILogger<TpropertyBll> logger;
        private readonly IRepository<tproperty> repository;
        private readonly TpropertyMapper mapper;

        public TpropertyBll(ILogger<TpropertyBll> logger, IRepository<tproperty> repository, TpropertyMapper mapper)
        {
            this.logger = logger;
            this.repository = repository;
            this.mapper = mapper;
        }

        public bool POST(TpropertyBlo property)
        {
            try
            {
                if (property == null)
                {
                    logger.LogError($"Property==null");
                    throw new ArgumentNullException("Property==null");
                }

                repository.Create(mapper.FromTpropertyBlo(property));
                logger.LogInformation($"Свойство успешно создано");
                return true;
            }
            catch (Exception ex)
            {
                logger.LogWarning($"Ошибка при создании свойства: ", ex);
                return false;
            }
        }

        public List<TpropertyBlo> GET()
        {
            try
            {
                var result = repository.ReadAll();
                var propertyList = new List<TpropertyBlo>();

                foreach (var item in result)
                {
                    propertyList.Add(mapper.ToTpropertyBlo(item));
                }
                logger.LogInformation($"Данные успешно отправлены");
                return propertyList;
            }
            catch (Exception ex)
            {
                logger.LogWarning($"Ошибка при отправке данных: ", ex);
                return new List<TpropertyBlo>();
            }
        }
        public TpropertyBlo GET(long id)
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
                    logger.LogError($"Свойство с id={id} не найден");
                    return null;
                }
                logger.LogInformation($"Данные успешно отправлены");
                return mapper.ToTpropertyBlo(result);
            }
            catch (Exception ex)
            {
                logger.LogWarning($"Ошибка при отправке данных: ", ex);
                return null;
            }
        }

        public bool PUT(TpropertyBlo property)
        {
            try
            {
                if (property == null)
                {
                    logger.LogError($"property==null");
                    throw new ArgumentNullException("property==null");
                }

                if (GET(property.id) == null)
                {
                    logger.LogError($"Свойство не найден");
                    return false;
                }
                repository.Update(mapper.FromTpropertyBlo(property));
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
                    logger.LogError($"Свойство с id={id} не найдено");
                    return false;
                }
                repository.Delete(id);
                logger.LogInformation($"Свойство успешно удалено");
                return true;
            }
            catch (Exception ex)
            {
                logger.LogError($"Ошибка при удалении свойства: ", ex);
                return false;
            }
        }
    }
}
