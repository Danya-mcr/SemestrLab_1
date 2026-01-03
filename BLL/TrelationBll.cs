using Blo;
using Core;
using Dao.Entities;
using Mapper;
using Microsoft.Extensions.Logging;

namespace BLL
{
    public class TrelationBll
    {
        private readonly ILogger<TrelationBll> logger;
        private readonly IRelation<trelation> repository;
        private readonly TrelationMapper mapper;

        public TrelationBll(ILogger<TrelationBll> logger, IRelation<trelation> repository, TrelationMapper mapper)
        {
            this.logger = logger;
            this.repository = repository;
            this.mapper = mapper;
        }
        public List<TrelationBlo> GETChild(long parentId)
        {
            try
            {
                var result = repository.ReadAllChild(parentId);
                var relationList = new List<TrelationBlo>();

                foreach (var item in result)
                {
                    relationList.Add(mapper.ToTrelationBlo(item));
                }

                logger.LogInformation($"Данные успешно отправлены");
                return relationList;
            }
            catch (Exception ex)
            {
                logger.LogWarning($"Ошибка при отправке данных: ", ex);
                return new List<TrelationBlo>();
            }
        }

        public TrelationBlo GETParent(long childId)
        {
            try
            {
                var result = repository.ReadParent(childId);
                logger.LogInformation($"Данные успешно отправлены");
                return mapper.ToTrelationBlo(result);
            }
            catch (Exception ex)
            {
                logger.LogWarning($"Ошибка при отправке данных: ", ex);
                return null;
            }
        }

        public TrelationBlo GETRelation(long parentId, long childId)
        {
            try
            {
                if (parentId == null || childId == null)
                {
                    logger.LogError($"parentId==null или childId==null");
                    throw new ArgumentNullException("parentId==null или childId==null");
                }

                var result = repository.ReadRelation(parentId, childId);
                logger.LogInformation($"Данные успешно отправлены");
                return mapper.ToTrelationBlo(result);
            }
            catch (Exception ex)
            {
                logger.LogWarning($"Ошибка при отправке данных: ", ex);
                return null;
            }
        }

        public bool POST(TrelationBlo relation)
        {
            try
            {
                if (relation == null)
                {
                    logger.LogError($"Relation==null");
                    throw new ArgumentNullException("Relation==null");
                }

                repository.Create(mapper.FromTrelationBlo(relation));
                logger.LogInformation($"Relation успешно создано");
                return true;
            }
            catch (Exception ex)
            {
                logger.LogWarning($"Ошибка при создании relation: ", ex);
                return false;
            }
        }

        public bool DELETE(long parentId, long childId)
        {
            try
            {
                if (parentId == null || childId == null)
                {
                    logger.LogError($"parentId==null или childId==null");
                    throw new ArgumentNullException("parentId==null или childId==null");
                }
                if (GETRelation(parentId, childId) == null)
                {
                    logger.LogError($"Relation с parentId={parentId} и childId={childId} не найдено");
                    return false;
                }
                repository.Delete(parentId, childId);
                logger.LogInformation($"Relation успешно удалено");
                return true;
            }
            catch (Exception ex)
            {
                logger.LogError($"Ошибка при удалении relation: ", ex);
                return false;
            }
        }
    }
}
