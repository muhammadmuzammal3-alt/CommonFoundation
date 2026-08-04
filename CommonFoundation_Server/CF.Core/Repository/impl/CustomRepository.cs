using CF.Domain.Core.Helpers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Linq.Dynamic.Core.Exceptions;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace CF.Domain.Core.Repository.Impl
{
    /// <summary>
    /// The generic repository class.
    /// </summary>
    public class CustomRepository<TEntity> : ICustomRepository<TEntity> where TEntity : class
    {
        private readonly DbContext _context;
        private readonly DbSet<TEntity> _dbSet;

        /// <summary>
        /// After save callback function, used for audit trail.
        /// </summary>
        public Action<object> AfterSave { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomRepository{TEntity}"/> class.
        /// </summary>
        /// <param name="context">DbContext</param>
        public CustomRepository(DbContext context)
        {
            _context = context;
            _dbSet = context.Set<TEntity>();
        }

        /// <summary>
        /// Gets the Entity.
        /// </summary>
        /// <param name="filter">The filter.</param>
        /// <param name="orderBy">The order by.</param>
        /// <param name="pageSize">The page size.</param>
        /// <param name="currentPage">The current page.</param>
        /// <returns>A QueryResult.</returns>
        public virtual QueryResult<TEntity> Get(
              string filter = null,
              string orderBy = null,
              int pageSize = 10,
              int currentPage = 1,
              params Expression<Func<TEntity, object>>[] includes)
        {
            int count;
            IQueryable<TEntity> query = _dbSet;

            foreach (Expression<Func<TEntity, object>> include in includes)
                query = query.Include(include);

            try
            {
                if (filter != null)
                    query = query.Where(filter);

                if (orderBy != null)
                    query = query.OrderBy(orderBy);

                count = query.Count();

                query = query.Skip((currentPage - 1) * pageSize)
                    .Take(pageSize);
            }
            catch (ParseException e)
            {
                throw new ArgumentException("Invalid Parameters", e);
            }

            return new QueryResult<TEntity>() { Count = count, List = query.ToList() };
        }

        public virtual QueryResult<TEntity> GetPaginatedByQuery(IQueryable<TEntity> query,
                                               string filter = null,
                                               string orderBy = "Id desc",
                                               int pageSize = 10,
                                               int currentPage = 1,
                                               params Expression<Func<TEntity, object>>[] includes)
        {
            int count;

            foreach (Expression<Func<TEntity, object>> include in includes)
                query = query.Include(include);

            try
            {
                if (filter != null)
                    query = query.Where(filter);

                if (orderBy != null)
                    query = query.OrderBy(orderBy);

                count = query.Count();

                query = query.Skip((currentPage - 1) * pageSize)
                    .Take(pageSize);
            }
            catch (ParseException e)
            {
                throw new ArgumentException("Invalid Parameters", e);
            }

            return new QueryResult<TEntity>() { Count = count, List = query.ToList() };
        }


        /// <summary>
        /// Gets the list of all active entities. (i.e. entities with IsActive equals to true)
        /// </summary>
        /// <param name="includes">The sub entities to include.</param>
        /// <param name="orderBy">The order by clause.</param>
        /// <returns>A QueryResult.</returns>
        public virtual async Task<QueryResult<TEntity>> GetAllActiveAsync(string orderBy, params Expression<Func<TEntity, object>>[] includes)
        {
            IQueryable<TEntity> query = _dbSet;

            foreach (var include in includes)
                query = query.Include(include);

            List<TEntity> list;
            try
            {
                query = query.OrderBy(orderBy);

                list = await query.ToListAsync();
            }
            catch (ParseException e)
            {
                throw new ArgumentException("Invalid Parameters", e);
            }

            return new QueryResult<TEntity>() { Count = list.Count, List = list };
        }

        /// <summary>
        /// Gets the query result based on passed parameters.
        /// </summary>
        /// <param name="query">The provided query to be used on entity.</param>
        /// <param name="filter">The filter expression.</param>
        /// <param name="includes">The inner objects that needs to be included.</param>
        /// <returns>A QueryResult.</returns>
        public virtual QueryResult<TEntity> Get(
              IQueryable<TEntity> query,
              string filter = null,
              string orderBy = null,
              params Expression<Func<TEntity, object>>[] includes)
        {
            foreach (Expression<Func<TEntity, object>> include in includes)
                query = query.Include(include);

            int count;

            try
            {
                if (filter != null)
                    query = query.Where(filter);

                if (orderBy != null)
                    query = query.OrderBy(orderBy);

                count = query.Count();
            }
            catch (ParseException e)
            {
                throw new ArgumentException("Invalid Parameters", e);
            }

            return new QueryResult<TEntity>() { Count = count, List = query.ToList() };
        }

        /// <summary>
        /// Gets the query result of the specified identity including sub entities.
        /// </summary>
        /// <param name="includes">The sub entities needs to be included.</param>
        /// <returns>A QueryResult.</returns>
        public virtual QueryResult<TEntity> Get(
              params Expression<Func<TEntity, object>>[] includes)
        {
            IQueryable<TEntity> query = _dbSet;

            foreach (Expression<Func<TEntity, object>> include in includes)
                query = query.Include(include);

            return new QueryResult<TEntity>() { List = query.ToList() };
        }

        /// <summary>
        /// Queries the repository.
        /// </summary>
        /// <param name="filter">The filter expression.</param>
        /// <param name="orderBy">The order by clause.</param>
        /// <returns>An IQueryable of generic entity.</returns>
        public virtual IQueryable<TEntity> Query(
            Expression<Func<TEntity, bool>> filter = null,
            Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy = null)
        {
            IQueryable<TEntity> query = _dbSet;

            if (filter != null)
                query = query.Where(filter);

            if (orderBy != null)
                query = orderBy(query);

            return query;
        }

        /// <summary>
        /// Gets the entity by its id.
        /// </summary>
        /// <param name="id">The id of entity.</param>
        /// <returns>The entity.</returns>
        public virtual ValueTask<TEntity> GetById(object id)
        {
            return _dbSet.FindAsync(id);
        }

        /// <summary>
        /// Gets the first or default entity.
        /// </summary>
        /// <param name="filter">The filter expression.</param>
        /// <param name="includes">The sub entities to include.</param>
        /// <returns>A TEntity.</returns>
        public virtual TEntity GetFirstOrDefault(Expression<Func<TEntity, bool>> filter = null,
            params Expression<Func<TEntity, object>>[] includes)
        {
            IQueryable<TEntity> query = _dbSet;

            foreach (Expression<Func<TEntity, object>> include in includes)
                query = query.Include(include);

            return query.FirstOrDefault(filter);
        }

        /// <summary>
        /// Inserts the entity.
        /// </summary>
        /// <param name="entity">The entity to be inserted.</param>
        public virtual void Insert(TEntity entity)
        {
            _dbSet.Add(entity);
        }

        /// <summary>
        /// Updates the entity.
        /// </summary>
        /// <param name="entity">The entity to be updated.</param>
        public virtual void Update(TEntity entity)
        {
            if (_context.Entry(entity).State == EntityState.Detached)
            {
                _dbSet.Attach(entity);
            }
            _context.Entry(entity).State = EntityState.Modified;
        }

        /// <summary>
        /// Counts the number of rows.
        /// </summary>
        /// <returns>An int values of number of rows.</returns>
        public int Count()
        {
            return _dbSet.Count();
        }

        /// <summary>
        /// Gets the transaction.
        /// </summary>
        /// <param name="isolation">The System.Data.IsolationLevel to use.</param>
        /// <returns>An IDbContextTransaction.</returns>
        public IDbContextTransaction GetTransaction(System.Data.IsolationLevel isolation)
        {
            return _context.Database.BeginTransaction(isolation);
        }

        /// <summary>
        /// Saves the changes in database.
        /// </summary>
        public virtual void SaveChanges(string userName)
        {
            var logs = new AuditHelper(_context).CreateAuditLogs(userName);
            _context.SaveChanges();
            AfterSave?.Invoke(logs);
        }
    }
}
