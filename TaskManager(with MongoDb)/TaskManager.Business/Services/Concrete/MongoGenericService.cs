using MongoDB.Driver;
using System.Linq.Expressions;
using TaskManager.Business.Services.Abstract;
using TaskManager.DataAccess.MongoContext;
using TaskManager.Entity.Entities;

namespace TaskManager.Business.Services.Concrete
{
    public class MongoGenericService<T> : IGeneric<T> where T : class
    {
        private readonly MongoDbContext _context;
        private readonly IMongoCollection<T> _collection;

        public MongoGenericService(MongoDbContext context)
        {
            _context = context;
            _collection = GetCollection();
        }

        private IMongoCollection<T> GetCollection()
        {
            return typeof(T).Name switch
            {
                nameof(User) => (IMongoCollection<T>)_context.Users,
                nameof(Tasks) => (IMongoCollection<T>)_context.Tasks,
                _ => throw new InvalidOperationException($"No collection configured for type {typeof(T).Name}")
            };
        }

        public void Add(T entity)
        {
            _collection.InsertOne(entity);
        }

        public int Count()
        {
            return (int)_collection.CountDocuments(FilterDefinition<T>.Empty);
        }

        public void Delete(int id)
        {
            FilterDefinition<T> filter = typeof(T).Name switch
            {
                nameof(User) => Builders<T>.Filter.Eq("UserId", id),
                nameof(Tasks) => Builders<T>.Filter.Eq("TaskId", id),
                _ => throw new InvalidOperationException($"No ID field configured for type {typeof(T).Name}")
            };

            var result = _collection.DeleteOne(filter);
            if (result.DeletedCount == 0)
            {
                throw new KeyNotFoundException($"Entity with ID {id} not found");
            }
        }

        public int FilteredCount(Expression<Func<T, bool>> predicate)
        {
            return (int)_collection.CountDocuments(predicate);
        }

        public T GetByFitered(Expression<Func<T, bool>> predicate)
        {
            return _collection.Find(predicate).FirstOrDefault();
        }

        public T GetById(int id)
        {
            FilterDefinition<T> filter = typeof(T).Name switch
            {
                nameof(User) => Builders<T>.Filter.Eq("UserId", id),
                nameof(Tasks) => Builders<T>.Filter.Eq("TaskId", id),
                _ => throw new InvalidOperationException($"No ID field configured for type {typeof(T).Name}")
            };

            var result = _collection.Find(filter).FirstOrDefault();
            if (result == null)
            {
                throw new KeyNotFoundException($"Entity with ID {id} not found");
            }
            return result;
        }

        public List<T> GetFilteredList(Expression<Func<T, bool>> predicate)
        {
            return _collection.Find(predicate).ToList();
        }

        public List<T> GetList()
        {
            return _collection.Find(FilterDefinition<T>.Empty).ToList();
        }

        public void Update(T entity)
        {
            int id = typeof(T).Name switch
            {
                nameof(User) => ((User)(object)entity).UserId,
                nameof(Tasks) => ((Tasks)(object)entity).TaskId,
                _ => throw new InvalidOperationException($"No ID field configured for type {typeof(T).Name}")
            };

            FilterDefinition<T> filter = typeof(T).Name switch
            {
                nameof(User) => Builders<T>.Filter.Eq("UserId", id),
                nameof(Tasks) => Builders<T>.Filter.Eq("TaskId", id),
                _ => throw new InvalidOperationException($"No ID field configured for type {typeof(T).Name}")
            };

            var result = _collection.ReplaceOne(filter, entity);
            if (result.MatchedCount == 0)
            {
                throw new KeyNotFoundException($"Entity with ID {id} not found");
            }
        }
    }
}