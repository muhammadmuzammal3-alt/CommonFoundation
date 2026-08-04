using AutoMapper;
using CF.Domain.Core;
using CF.Domain.Core.Entities;
using CF.Domain.Core.Helpers;
using CF.Domain.Core.Repository;
using CF.Domain.Core.Repository.impl;
using CF.EventBus.RabbitMQ.Event;
using CF.EventBus.RabbitMQ.Sender;
using CF.Shared.Models;
using CF.Shared.Models.Helpers;
using CF.Shared.Services.Helpers;
using CF.TotalCare.Api.Controllers;
using CF.TotalCare.Api.Models;
using CF.TotalCare.Domain.Database;
using CF.TotalCare.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Linq.Dynamic.Core.Exceptions;
using System.Text;

namespace CF.TotalCare.Api.Services.AllMessages.Impl
{
    public class InCommingMessagesService : BaseService, IInCommingMessagesService
    {

        private readonly ILogger _logger;
        private readonly IMapper _mapper;
        private readonly ICustomEntityRepository<IncommingMessageEntity> _IncommingMessageRepository;
        protected readonly IRepository<ServicePointEntity> _cfServicePointRepository;
        protected readonly ICustomEntityRepository<MessageCommentEntity> _messageCommentEntity;
        protected readonly IRepository<LocationEntity> _cfLocationRepository;
        private readonly ICustomEntityRepository<ColourEntity> _colourRepository;

        public InCommingMessagesService(IMapper mapper,
                                      IEventSender sender,
                                      CFDbContext cfContext,
                                      TotalCareContext context,
                                      ILogger<IncommingMessagesController> logger,
                                      IHttpContextAccessor httpContext) : base(httpContext)
        {

            _cfLocationRepository = new GenericRepository<LocationEntity>(cfContext);
            _colourRepository = new CustomEntityRepository<ColourEntity>(context);
            _messageCommentEntity = new CustomEntityRepository<MessageCommentEntity>(context);
            _IncommingMessageRepository = new CustomEntityRepository<IncommingMessageEntity>(context);
            _cfServicePointRepository = new GenericRepository<ServicePointEntity>(cfContext);

            ((CustomEntityRepository<IncommingMessageEntity>)_IncommingMessageRepository).AfterSave = (logs) =>
            {
                sender.SendEvent(new MQEvent<List<AuditEntry>>("audit_event", (List<AuditEntry>)logs));
            };

            _mapper = mapper;
            _logger = logger;
        }

        private static QueryResult<InCommingMessagesModel> Get(IQueryable<InCommingMessagesModel> query,
                                                         string filter = null,
                                                         string orderBy = "Id desc",
                                                         int pageSize = 10,
                                                         int currentPage = 1)
        {
            int count;

            try
            {
                if (filter != null)
                    query = query.Where(filter);

                if (orderBy != null)
                    query = query.OrderBy(orderBy);

                count = query.Count();

                query = query.AsQueryable().Skip((currentPage - 1) * pageSize)
                    .Take(pageSize);
            }
            catch (ParseException e)
            {
                throw new ArgumentException("Invalid Parameters", e);
            }

            return new QueryResult<InCommingMessagesModel>() { Count = count, List = query.ToList() };
        }


        /// <summary>
        /// Get All Incoming Messages
        /// </summary>
        /// <param name="queryStringParams"></param>
        /// <returns>Incoming Messages</returns>
        public Shared.Models.PagedResult<InCommingMessagesModel> GetAll(QueryStringParams queryStringParams)
        {
            _logger.LogInformation("Get Called with params: {QueryStringParams}", queryStringParams);
            Shared.Models.PagedResult<InCommingMessagesModel> result = null;
            try
            {
                //Field Declaration block
                List<IncommingMessageEntity> queryResult = new();
                List<InCommingMessagesModel> messagesList = new();
                List<ServicePointModel> servicePoints = new();
                string spFilterExpression = null;

                if (!string.IsNullOrWhiteSpace(queryStringParams.FilterExpression) && queryStringParams.FilterExpression.Contains("servicePoints"))
                {
                    //Extract service point filter expression from Filter expression to run both filter seperatly
                    spFilterExpression = ExtractSubFilterExpressionFromFilterExpression(queryStringParams, "servicePoints");

                    //As 'servicePoints' must be remove to filter it 
                    spFilterExpression = spFilterExpression.Replace("servicePoints.", "");
                }
              
                //Set filter expression null if it is Empty.
                if (string.IsNullOrWhiteSpace(queryStringParams.FilterExpression))
                    queryStringParams.SetFilterExpression(null);

                if (!string.IsNullOrEmpty(queryStringParams.FilterExpression))
                {
                    queryResult = _IncommingMessageRepository.Query()
                                           .Include(x => x.Severity)
                                           .Include(x => x.MessageReceived)
                                           .Include(x => x.TblTcmessageComments)
                                           .Include(x => x.GlobalMessage).ToList();

                    //Mapping IncommingMessages to Model
                    messagesList = _mapper.Map<List<InCommingMessagesModel>>(queryResult);

                    messagesList = Get(messagesList.AsQueryable(),
                                        queryStringParams.FilterExpression,
                                        queryStringParams.OrderBy,
                                        queryStringParams.PageSize,
                                        queryStringParams.PageNumber).List;


                }
                else
                {
                    //Pagination call
                    queryResult = _IncommingMessageRepository.Get(
                                                                queryStringParams.FilterExpression,
                                                                queryStringParams.OrderBy,
                                                                queryStringParams.PageSize,
                                                                queryStringParams.PageNumber,
                                                                x => x.Severity,
                                                                x => x.MessageReceived,
                                                                x => x.GlobalMessage,
                                                                x => x.TblTcmessageComments).List;

                    //Mapping IncommingMessages to Model
                    messagesList = _mapper.Map<List<InCommingMessagesModel>>(queryResult);
                }


                //Getting all service points with Location and ServicePointGroupSPs
                var servicePointQuery1 = _cfServicePointRepository.Query()
                                         .Include(x => x.Location)
                                         .Include(x => x.ServicePointGroupSPs)
                                            .ThenInclude(x => x.ServicePointGroup);

                //Mapping Service Points to Model
                servicePoints = _mapper.Map<List<ServicePointModel>>(servicePointQuery1);

                //create data table
                //DataTable dataTable = BuildDataTable(servicePoints);

                ////data view
                //DataView dataView = dataTable.DefaultView;

                ////dataView.RowFilter = spFilterExpression;

                //var temp = dataTable.AsEnumerable().ToList();

                //var temp1 = dataTable.Select().AsQueryable().Where(spFilterExpression);


                if (spFilterExpression != null)
                {
                    var temp = servicePoints.AsQueryable();
                    //Filter service Points
                    servicePoints = servicePoints.AsQueryable().Where(spFilterExpression).ToList();
                }

                //Total IncommingMessages
                int total = queryResult.Count;

                //Adding related LocationIds in model.
                var locationIds = servicePoints.Select(x => x.LocationId).ToList();

                //Getting Address corresponding to the locationIds
                var locations = _cfLocationRepository.Query(x => locationIds.Contains(x.Id))
                                                            .Include(x => x.Address)
                                                                .ThenInclude(x => x.City)
                                                                    .ThenInclude(x => x.Country)
                                                            .ToList();


                //Putting location's address into service points model
                servicePoints.ForEach(x =>
                {
                    x.Location = _mapper.Map<LocationModel>(locations.Where(y => y.Id == x.LocationId).FirstOrDefault());
                });

                //Adding colourIds list
                var colourIds = messagesList.Select(x => x.ColourId).ToList();

                //Getting Colour corresponding to colourIds
                var colours = _colourRepository.Query(x => colourIds.Contains(x.Id)).ToList();

                //adding service point to messagesList
                messagesList.ForEach(x =>
                {
                    //Assigning colours
                    x.ColourB = colours.Where(z => z.Id == x.ColourId).Select(k => k.ColourB).FirstOrDefault();

                    //Assing service points
                    x.ServicePoints = servicePoints.Where(y => y.Id == x.ServicePointId).FirstOrDefault();

                });

                //If there is filter applied on service points make sure only those all messages..
                //..returns whose service point is not null. (i.e service points that is filtered will return)
                if (spFilterExpression != null)
                    messagesList = messagesList.Where(x => x.ServicePoints != null).ToList();

                result = new Shared.Models.PagedResult<InCommingMessagesModel>(
                        total,
                        queryStringParams.PageNumber,
                        messagesList,
                        queryStringParams.PageSize
                    );

            }
            catch (ArgumentException e)
            {
                // Log error message
                _logger.LogError(e, "{Message}: {Exception}", e.Message, e.ToString());
                throw;
            }
            return result;
        }

        public static List<T> BindList<T>(DataTable dt)
        {
            // Example 1:
            // Get private fields + non properties
            //var fields = typeof(T).GetFields(BindingFlags.NonPublic | BindingFlags.Instance);

            // Example 2: Your case
            // Get all public fields
            var fields = typeof(T).GetFields();

            List<T> lst = new List<T>();

            foreach (DataRow dr in dt.Rows)
            {
                // Create the object of T
                var ob = Activator.CreateInstance<T>();

                foreach (var fieldInfo in fields)
                {
                    foreach (DataColumn dc in dt.Columns)
                    {
                        // Matching the columns with fields
                        if (fieldInfo.Name == dc.ColumnName)
                        {
                            // Get the value from the datatable cell
                            object value = dr[dc.ColumnName];

                            // Set the value into the object
                            fieldInfo.SetValue(ob, value);
                            break;
                        }
                    }
                }

                lst.Add(ob);
            }

            return lst;
        }

        // <T> is the type of data in the list.
        // If you have a List<int>, for example, then call this as follows:
        // List<int> ListOfInt;
        // DataTable ListTable = BuildDataTable<int>(ListOfInt);
        public static DataTable BuildDataTable<T>(IList<T> lst)
        {
            //create DataTable Structure
            DataTable tbl = CreateTable<T>();
            Type entType = typeof(T);
            PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(entType);
            //get the list item and add into the list
            foreach (T item in lst)
            {
                DataRow row = tbl.NewRow();
                foreach (PropertyDescriptor prop in properties)
                {
                    var value = prop.GetValue(item);
                    if(value != null)
                        row[prop.Name] = value;
                }
                tbl.Rows.Add(row);
            }
            return tbl;
        }

        private static DataTable CreateTable<T>()
        {
            //T –> ClassName
            Type entType = typeof(T);
            //set the datatable name as class name
            DataTable tbl = new DataTable(entType.Name);
            //get the property list
            PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(entType);
            foreach (PropertyDescriptor prop in properties)
            {
                //add property as column
                tbl.Columns.Add(prop.Name, Nullable.GetUnderlyingType(
                                            prop.PropertyType) ?? prop.PropertyType);
            }
            return tbl;
        }
        private static string ExtractSubFilterExpressionFromFilterExpression(QueryStringParams queryStringParams, string identifier)
        {
            //Split filter expression on the bassis of ')&&' to create list 
            var filterExpressionList = queryStringParams.FilterExpression.Split(")&&").ToList();

            //service point filter expression list
            List<string> subFilterExpressionList = new();

            //find service points from the list
            for (int i = 0; i < filterExpressionList.Count; i++)
            {
                //remove open prenthesis if exist
                filterExpressionList[i] = filterExpressionList[i].Replace("(", String.Empty);

                //If identifier (i.e. servicePoints in this case) exist add in new list
                if (filterExpressionList[i].Contains(identifier))
                {
                    subFilterExpressionList.Add(filterExpressionList[i]);
                }

            }

            //remove all sub filter expresion from main filter expression
            filterExpressionList.RemoveAll(x => subFilterExpressionList.Contains(x));

            //Now re-create filter expression for main filter expression
            var filterExpression = new StringBuilder(string.Join(")&&", filterExpressionList));

            //Count number of close perenthesis which will be use to add open perenthesis later
            var noOfOpenPerenthesis = filterExpression.ToString().Count(x => x == ')');

            StringBuilder operPerenthsis = new("");
            operPerenthsis = operPerenthsis.Append('(', noOfOpenPerenthesis);

            //Add open perenthesis up front
            var fullFilterExpression = filterExpression.Insert(0, operPerenthsis).ToString();

            //set updated filter expression
            queryStringParams.SetFilterExpression(fullFilterExpression);

            //Now re-create filter expression for sub filter expression
            var subFilterExpressionBuilder = new StringBuilder(string.Join(")&&", subFilterExpressionList));

            //Count number of close perenthesis which will be use to add open perenthesis later
            noOfOpenPerenthesis = subFilterExpressionBuilder.ToString().Count(x => x == ')');

            operPerenthsis = new("");
            operPerenthsis = operPerenthsis.Append('(', noOfOpenPerenthesis);

            //return sub filter expression
            return subFilterExpressionBuilder.Insert(0, operPerenthsis).ToString();
        }


        /// <summary>
        /// Get comment with particular incommingMessage id
        /// </summary>
        /// <param name="incommingMessageId"></param>
        /// <returns>List of comments</returns>
        public List<MessageCommentModel> GetComments(long incommingMessageId)
        {

            //Getting message comment/s with specific incomming message
            var messageCommentList  = _messageCommentEntity.Query(x => x.IncommingMessageId == incommingMessageId)
                                                           .ToList();

            //Map to model
            var model =  _mapper.Map<List<MessageCommentModel>>(messageCommentList);

            //Return mapping model
            return model;
        }

        /// <summary>
        /// Add comment
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public MessageCommentAddModel PostComments(MessageCommentAddModel model)
        {

            //Mapping to message comment entity
            var entity = _mapper.Map<MessageCommentEntity>(model);

            //Assigning UserId and UserName
            entity.UserId = UserId;
            entity.Author = UserName;

            //Assigning Time stamp
            entity.TimeStamp = DateTime.UtcNow;

            //Save comment
            _messageCommentEntity.Insert(entity);
            _messageCommentEntity.SaveChanges(UserName);

            //Return mapping model
            return _mapper.Map<MessageCommentAddModel>(entity);
        }
    }
}
