
using AutoMapper;
using CF.Domain.Core;
using CF.Domain.Core.Entities;
using CF.Domain.Core.Helpers;
using CF.Domain.Core.Repository;
using CF.Domain.Core.Repository.impl;
using CF.EventBus.RabbitMQ.Event;
using CF.EventBus.RabbitMQ.Sender;
using CF.Shared.Models;
using CF.Shared.Models.Constants;
using CF.Shared.Models.Models;
using CF.Shared.Mvc.Resources;
using CF.Shared.Services.Constants;
using CF.Shared.Services.Helpers;
using CF.Shared.Services.Localizations;
using CF.TotalCare.Api.Helpers;
using CF.TotalCare.Api.Models;
using CF.TotalCare.Domain.Database;
using CF.TotalCare.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;

namespace CF.TotalCare.Api.Services.DowntimeMessageCategory.Impl
{
    public class DowntimeMessageCategoryService: BaseService, IDowntimeMessageCategoryService
    {
        private readonly IConfiguration _configuration;
        private readonly IMapper _mapper;
        private readonly ILogger _logger;
        private readonly ICustomEntityRepository<DowntimeMessageCategoryEntity> _repositoryMessageCategory;
        private readonly ICustomEntityRepository<DowntimeCategorySetupEntity> _repositoryCategorySetup;
        private readonly ICustomEntityRepository<DowntimeMessageOrganizationsEntity> _repositoryOrganization;
        private readonly IRepository<OrganizationEntity> _cfOrganizationRepository;
        private readonly ICustomEntityRepository<GlobalMessageEntity> _globalMessageRepository;
        private readonly ILocalizationsService _localizationsService;

        private List<string> dict = new List<string>();
        private List<string> Parent = new List<string>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DowntimeMessageCategoryService"/> class.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <param name="configuration"></param>
        /// <param name="mapper">The mapper.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="httpContext"></param>
        /// <param name="sender">The sender.</param>
        public DowntimeMessageCategoryService(TotalCareContext context,
                                              CFDbContext cfContext,
                                              IConfiguration configuration,
                                              IMapper mapper,
                                              ILogger<DowntimeMessageCategoryService> logger,
                                              IEventSender sender,
                                              IHttpContextAccessor httpContext,
                                              ILocalizationsService localizationsService) : base(httpContext)
        {
            if (sender is null)
            {
                throw new ArgumentNullException(nameof(sender));
            }

            _repositoryMessageCategory = new CustomEntityRepository<DowntimeMessageCategoryEntity>(context);
            _repositoryCategorySetup = new CustomEntityRepository<DowntimeCategorySetupEntity>(context);
            _repositoryOrganization = new CustomEntityRepository<DowntimeMessageOrganizationsEntity>(context);
            _cfOrganizationRepository = new GenericRepository<OrganizationEntity>(cfContext);
            _globalMessageRepository = new CustomEntityRepository<GlobalMessageEntity>(context);
            _configuration = configuration;
            _logger = logger;
            _mapper = mapper;
            _localizationsService = localizationsService;
            dict = new List<string>();
            Parent = new List<string>();


            ((CustomEntityRepository<DowntimeMessageCategoryEntity>)_repositoryMessageCategory).AfterSave = (logs) =>
                sender.SendEvent(new MQEvent<List<AuditEntry>>("audit_event", (List<AuditEntry>)logs));

        }

        public Shared.Models.PagedResult<DowntimeMessageCategoryModel> GetAll(QueryStringParams queryStringParams)
        {
            _logger.LogInformation("Get Called with params: {QueryStringParams}", queryStringParams);
            Shared.Models.PagedResult<DowntimeMessageCategoryModel> result = null;
            try
            {
                //Get all DowntimeMessageCategory with pagination
                var queryResult = _repositoryMessageCategory.Get(queryStringParams.FilterExpression,
                                                            queryStringParams.OrderBy,
                                                            queryStringParams.PageSize,
                                                            queryStringParams.PageNumber,
                                                            x => x.DowntimeMessageOrganizations);


                int total = queryResult.Count;

                IEnumerable<DowntimeMessageCategoryEntity> List = queryResult.List;

                //Get all organization ids
                var organizations = _cfOrganizationRepository.Query().ToList();


                result = new Shared.Models.PagedResult<DowntimeMessageCategoryModel>(
                        total,
                        queryStringParams.PageNumber,
                        List.Select(x => 
                        {
                            var model = _mapper.Map<DowntimeMessageCategoryModel>(x);

                            if(x.DowntimeMessageOrganizations.Count > 0)
                            {
                                var orgIdsList = x.DowntimeMessageOrganizations.Select(y => y.OrganizationId).ToList();
                                model.Organizations = _mapper.Map<List<OrganizationModel>>(organizations.Where(y => orgIdsList.Contains(y.Id)).ToList());
                            }
                            
                            return model;
                        }),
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

        /// <summary>
        /// This function Builds a tree of the list of Downtime Categories.
        /// </summary>
        /// <param name="tree"></param>
        /// <returns>A list of Downtime categories.</returns>
        private List<TreeModel> BuildTree(List<TreeModel> tree, long downtimeMessageCategoryId)
        {
            var list = _mapper.Map<List<TreeModel>>(_repositoryCategorySetup.Query(x => x.DowntimeMessageCategoryId == downtimeMessageCategoryId).ToList());

            TreeHelperFunctions.UpdateCompleteName(list, ScreenIds.DowntimeCategoryListScreenId);
            TreeHelperFunctions.UpdateIsOpen(tree, list, ScreenIds.DowntimeCategoryListScreenId);

            var roots = TreeHelperFunctions.BuildBranches(list, ScreenIds.DowntimeCategoryListScreenId);

            //returning key in description
            roots.ForEach(x => x.Description = ILocalizationsService.CreateUniqueKey(x.Id.ToString(), ScreenIds.DowntimeCategoryListScreenId));

            return roots;
        }

        /// <summary>
        /// Are the name already used.
        /// </summary>
        /// <param name="nodeId">The node id.</param>
        /// <param name="parentId">The parent node id.</param>
        /// <param name="description">The description.</param>
        /// <returns>A bool.</returns>
        private bool IsNameAlreadyUsed(long? nodeId, long? parentId, string description, long downtimeMessageCategoryId)
        {
            var list = _mapper.Map<List<TreeModel>>(_repositoryCategorySetup.Query(x => x.DowntimeMessageCategoryId == downtimeMessageCategoryId).AsNoTracking().ToList());

            if (parentId == null)
            {
                // User is adding or editing root node, so search in root nodes.
                var rootNodes = list.Where(x => x.ParentId == null);
                return rootNodes.FirstOrDefault(x => x.Id != nodeId &&
                                    string.Compare(x.Description, description, true) == 0) != null;
            }
            return TreeHelperFunctions.CheckDuplicateName(description, nodeId, parentId, list);
        }

        /// <summary>
        /// Get all active DowntimeMessageCategory  
        /// </summary>
        /// <returns>List of all active DowntimeMessageCategory</returns>
        public GenericResponse<List<TreeModel>> GetCategorySetupTree(long id)
        {
            return new GenericResponse<List<TreeModel>>
            {

                Items = BuildTree(null, id)
            };
        }

        /// <summary>
        /// Gets the active leaves of the tree.
        /// </summary>
        /// <returns>A list of global categories.</returns>
        public GenericResponse<List<TreeModel>> GetLeaves(long downtimeMessageCategoryId)
        {
            var list = _mapper.Map<List<TreeModel>>(_repositoryCategorySetup.Query(x => x.DowntimeMessageCategoryId == downtimeMessageCategoryId).ToList());

            var parents = list.Where(x => x.ParentId != null).Select(x => x.ParentId);
            var children = list.Where(x => !parents.Contains(x.Id));

            var leaves = children.Select(x => _mapper.Map<TreeModel>(x)).ToList();

            leaves.ForEach(x => x.Path = TreeHelperFunctions.BuildPath(x.ParentId, x.Description, list, ScreenIds.DowntimeCategoryListScreenId));

            return new GenericResponse<List<TreeModel>>
            {
                Items = leaves
            };
        }

        /// <summary>
        /// Get all active DowntimeMessageCategory  
        /// </summary>
        /// <returns>List of all active DowntimeMessageCategory</returns>
        public List<DowntimeMessageCategoryUpdateModel> GetActive()
        {
            //Get all active services with service points to get isCreitical
            var result = _repositoryMessageCategory.GetAllActiveAsync("Id desc",x=>x.DowntimeCategorySetup,x=>x.DowntimeMessageOrganizations);

            return result.Result.List.Select(x =>
            {
                var model = _mapper.Map<DowntimeMessageCategoryUpdateModel>(x);
                return model;

            }).ToList();
        }

        /// <summary>
        /// Get all active DowntimeMessageCategory  
        /// </summary>
        /// <returns>List of all active DowntimeMessageCategory</returns>
        public List<DowntimeCategoryListModel> GetShortDescription()
        {
            //Get all active services with service points to get isCreitical
            var result = _repositoryMessageCategory.Query().ToList();

            return result.Select(x =>
            {
                var model = _mapper.Map<DowntimeCategoryListModel>(x);
                return model;

            }).ToList();
        }

        /// <summary>
        /// Get all active DowntimeMessageCategory  
        /// </summary>
        /// <returns>List of all active DowntimeMessageCategory</returns>
        public List<MessageAndCodeWithGlobalCategoryModel> GetGlobalMessages()
        {
            //Get all active services with service points to get isCreitical
            var result = _globalMessageRepository.Query(x => x.DowntimeCategorySetupId == null).Include(x => x.GlobalCategory)
                                                 .ToList();

            return result.Select(x =>
            {
                var model = _mapper.Map<MessageAndCodeWithGlobalCategoryModel>(x);
                model.GlobalCategory = _mapper.Map<GlobalCategoryModel>(x.GlobalCategory);

                if (model.GlobalCategory != null)
                    model.GlobalCategory.Description = ILocalizationsService.CreateUniqueKey(model.GlobalCategory.Id.ToString(), ScreenIds.GlobalCategoriesScreenId);

                model.Message = ILocalizationsService.CreateUniqueKey(x.Id.ToString(), ScreenIds.GlobalMessagesScreenId);
                return model;

            }).ToList();
        }

        /// <summary>
        /// Gets the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>A DowntimeMessageModel Model.</returns>
        public List<TreeModel> Get(int id)
        {
            var tree = BuildTree(null, id);

            var list = new List<TreeModel>();

            TreeHelperFunctions.ConvertToList(list, tree);

            var parents = list.Where(x => x.ParentId != null).Select(x => x.ParentId);

            var leaves = list.Where(x => !parents.Contains(x.Id)).ToList();

            var leavesIds = leaves.Select(x => x.Id).ToList();

            var globalMessages =  _globalMessageRepository.Query(x => leavesIds.Contains((long)x.DowntimeCategorySetupId)).ToList();

            var messagesTree = _mapper.Map<List<TreeModel>>(list);

            messagesTree.ForEach(x =>
            {
                var messages = globalMessages.Where(y => y.DowntimeCategorySetupId == x.Id).ToList();

                x.GlobalMessages = _mapper.Map<List<MessageAndCodeModel>>(messages);

            });

            return tree;
        }

        /// <summary>
        /// Posts the entity.
        /// </summary>
        /// <param name="model">The model of the entity.</param>
        /// <returns>An ActionResult.</returns>
        /// <returns>An null if input parameters are not valid.</returns>
        public DowntimeMessageCategoryUpdateModel PostListSetup(DowntimeMessageCategoryAddModel model)
        {
            using var trans = _repositoryMessageCategory.GetTransaction();
            try
            {
                var categoryEntity = _mapper.Map<DowntimeMessageCategoryEntity>(model);
                _repositoryMessageCategory.Insert(categoryEntity);
                _repositoryMessageCategory.SaveChanges(UserName);

                //saving OrganizationIds list against DowntimeMessageCategory
                if (model.OrganizationIds != null && model.OrganizationIds.Count > 0)
                {
                    foreach (var organizationId in model.OrganizationIds)
                    {
                        DowntimeMessageOrganizationsEntity entityOrg = new()
                        {
                            OrganizationId = organizationId,
                            DowntimeMessageCategoryId = categoryEntity.Id
                        };

                        _repositoryOrganization.Insert(entityOrg);
                    }
                    _repositoryOrganization.SaveChanges(UserName);
                }

                DowntimeMessageCategoryUpdateModel response = _mapper.Map<DowntimeMessageCategoryUpdateModel>(categoryEntity);

                _logger.LogInformation("{DowntimeMessageCategoryEntity} inserted with id: {DowntimeMessageCategoryEntityId}", nameof(DowntimeMessageCategoryEntity), categoryEntity.Id);
                trans.Commit();
                return (response);
            }
            catch (Exception e)
            {
                trans.Rollback();

                // Log error message
                _logger.LogError(e, "{Message}: {Exception}", e.Message, e.ToString());

                throw;
            }
        }


        /// <summary>
        /// Posts the entity.
        /// </summary>
        /// <param name="model">The model of the entity.</param>
        /// <returns>An ActionResult.</returns>
        /// <returns>An null if input parameters are not valid.</returns>
        public GenericResponse<List<TreeModel>> PostCategorySetup(DowntimeCategorySetupAddModel model)
        {
            if (IsNameAlreadyUsed(null, model.ParentId, model.Description, model.DowntimeMessageCategoryId))
                return new GenericResponse<List<TreeModel>>
                {
                    Key = MsgKeys.RecordWithSameNameExists,
                    Type = MessageConstants.Error
                };

            // Associate messages with new leaf (if any)
            List<GlobalMessageEntity> msgsList = new();

            if (model.ParentId != null)
            {
                var query = _repositoryCategorySetup.Query(x => x.Id == model.ParentId.Value)
                                                     .Include(x => x.GlobalMessages);

                var parent = query.FirstOrDefault();

                if (parent == null)
                    return new GenericResponse<List<TreeModel>>
                    {
                        Key = MsgKeys.ObjectNotExists,
                        Type = MessageConstants.Error
                    };

                if (parent != null && parent.GlobalMessages.Count > 0)
                    msgsList = parent.GlobalMessages.ToList();
            }

            using var trans = _repositoryCategorySetup.GetTransaction();
            try
            {
                var setupEntity = _mapper.Map<DowntimeCategorySetupEntity>(model);
                _repositoryCategorySetup.Insert(setupEntity);
                _repositoryCategorySetup.SaveChanges(UserName);

                setupEntity.SequenceId = setupEntity.Id;

                _repositoryCategorySetup.Update(setupEntity);
                _repositoryCategorySetup.SaveChanges(UserName);

                var response = new GenericResponse<List<TreeModel>>();
                if (msgsList.Count > 0)
                {
                    msgsList.ForEach(x => x.DowntimeCategorySetupId = setupEntity.Id);
                    _globalMessageRepository.SaveChanges(UserName);

                    response.Key = MsgKeys.MsgsWillBeShifted;
                    response.Type = MessageConstants.Info;
                }

                //Add key to Translation table if it not exist already
                _localizationsService.UpsertKey(setupEntity.Id.ToString(), model.Description, ScreenIds.DowntimeCategoryListScreenId);

                _logger.LogInformation("{DowntimeCategorySetupEntity} inserted with id: {DowntimeCategorySetupEntityId}", nameof(DowntimeCategorySetupModel), setupEntity.Id);
                trans.Commit();
                response.Items = BuildTree(model.Tree, model.DowntimeMessageCategoryId);

                return response;
            }
            catch (Exception e)
            {
                trans.Rollback();

                // Log error message
                _logger.LogError(e, "{Message}: {Exception}", e.Message, e.ToString());

                throw;
            }
        }


        /// <summary>
        /// Updates the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <param name="model">The model of the entity.</param>
        /// <returns>A Task.</returns>
        /// <returns>Null if input parameters are invalid.</returns>
        public GenericResponse<List<TreeModel>> PutCategorySetup(int id, DowntimeCategorySetupUpdateModel model)
        {
            if (IsNameAlreadyUsed(model.Id, model.ParentId, model.Description, model.DowntimeMessageCategoryId))
                return new GenericResponse<List<TreeModel>>
                {
                    Key = MsgKeys.RecordWithSameNameExists,
                    Type = MessageConstants.Error
                };

            using var trans = _repositoryCategorySetup.GetTransaction();
            try
            {
                var setupEntity = _mapper.Map<DowntimeCategorySetupEntity>(model);

                setupEntity.IsActive = true;

                if (model.SequenceId <= 0) model.SequenceId = model.Id;

                _repositoryCategorySetup.Update(setupEntity);
                _repositoryCategorySetup.SaveChanges(UserName);

                //Add key to Translation table if it not exist already
                _localizationsService.UpsertKey(model.Id.ToString(), model.Description, ScreenIds.DowntimeCategoryListScreenId);

                var response = new GenericResponse<List<TreeModel>>();
                _logger.LogInformation("{DowntimeCategorySetupEntity} updated with id: {DowntimeCategorySetupEntityId}", nameof(DowntimeCategorySetupEntity), setupEntity.Id);

                trans.Commit();
                return new GenericResponse<List<TreeModel>>
                {
                    Key = MsgKeys.UpdatedSuccessfully,
                    Type = MessageConstants.Info,
                    Items = BuildTree(model.Tree, model.DowntimeMessageCategoryId)
                };
            }
            catch (Exception e)
            {
                trans.Rollback();

                // Log error message
                _logger.LogError(e, "{Message}: {Exception}", e.Message, e.ToString());

                throw;
            }
        }

        /// <summary>
        /// Change Parent of a global category.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="model"></param>
        /// <returns>Generic response which contains Changed Parent global category.</returns>
        public GenericResponse<List<TreeModel>> ChangeParent(DowntimeCategorySetupUpdateModel model)
        {

            //Get GlobalCategoryEntity of Moving Node From Database
            var entity1 = _repositoryCategorySetup.Query(x => x.Id == model.Id).SingleOrDefault();
            var entity = _mapper.Map<TreeModel>(entity1);

            //List of global category
            var listOfGlobalCategory = _mapper.Map<List<TreeModel>>(_repositoryCategorySetup.Query().AsNoTracking().ToList());

            var currentEntityParent = entity;
            if (entity.ParentId != null)
                currentEntityParent = TreeHelperFunctions.FindRoot(entity.ParentId.Value, listOfGlobalCategory);

            //Go To the Top Root Parent Node of Specific Root Which Receive the Node 
            var parentModel = TreeHelperFunctions.FindRoot(model.ParentId.Value, listOfGlobalCategory);

            //Making List of Descriptions of Moving Node
            var descAndIdListOfCurrentNode = CreateDescriptionAndIDListOfCurrentNode(entity, listOfGlobalCategory);

            //Making List of Descriptions of all nodes of Specific Branch In Which we want to move a Node
            var descAndIdListOfTargetNode = CreateDescriptionAndIDListOfParentNode(parentModel, listOfGlobalCategory);

            //Now Check the All Descriptions of moving node present in List of Descriptions of all nodes of
            //Specific Branch In Which we want to move a Node
            if (currentEntityParent.Id != parentModel.Id)
            {
                foreach (var item in descAndIdListOfCurrentNode)
                {
                    //If Any Description of Moving Node Found in Specific Branch Return Error
                    if (descAndIdListOfTargetNode.Contains(item))
                        return new GenericResponse<List<TreeModel>>
                        {
                            Key = MsgKeys.RecordWithSameNameExists,
                            Type = MessageConstants.Error,
                            Items = model.Tree
                        };
                }
            }

            // Associate messages with new leaf (if any)
            List<GlobalMessageEntity> msgsList = new();

            if (model.ParentId != null)
            {
                var query = _repositoryCategorySetup.Query(x => x.Id == model.ParentId.Value)
                                                     .Include(x => x.GlobalMessages);

                var parent = query.FirstOrDefault();

                if (parent == null)
                    return new GenericResponse<List<TreeModel>>
                    {
                        Key = MsgKeys.ObjectNotExists,
                        Type = MessageConstants.Error
                    };

                if (parent != null && parent.GlobalMessages.Count > 0)
                    msgsList = parent.GlobalMessages.ToList();
            }

            if (entity1.ParentId == null)
            {
                var childs = _repositoryCategorySetup.Query(c => c.ParentId == entity1.Id).ToList();

                if (childs.Count > 0)
                {
                    childs.ForEach(x => {
                        x.ParentId = null;
                        _repositoryCategorySetup.Update(x);
                    });

                }
            }

            entity1.IsActive = true;
            entity1.ParentId = model.ParentId;

            if (model.SequenceId <= 0) entity1.SequenceId = entity1.Id;

            _repositoryCategorySetup.Update(entity1);
            _repositoryCategorySetup.SaveChanges(UserName);

            if (msgsList.Count > 0)
            {
                msgsList.ForEach(x => x.DowntimeCategorySetupId = entity1.Id);
                _globalMessageRepository.SaveChanges(UserName);
            }

            return new GenericResponse<List<TreeModel>>
            {
                Key = MsgKeys.UpdatedSuccessfully,
                Type = MessageConstants.Info,
                Items = BuildTree(model.Tree, model.DowntimeMessageCategoryId)
            };
        }

        /// <summary>
        /// Creates the description and id list of current node.
        /// </summary>
        /// <param name="current">The current.</param>
        /// <param name="allItems">The all items.</param>
        /// <returns>A list of string.</returns>
        public List<string> CreateDescriptionAndIDListOfCurrentNode(TreeModel current,
                                                                     List<TreeModel> allItems)
        {
            dict.Add(current.Description);
            var childs = allItems.Where(c => c.ParentId == current.Id).ToList();
            if (childs.Count > 0)
            {
                childs.ForEach(x => {
                    CreateDescriptionAndIDListOfCurrentNode(x, allItems);
                });

            }
            return dict;
        }

        /// <summary>
        /// Creates the description and id list of parent node.
        /// </summary>
        /// <param name="current">The current.</param>
        /// <param name="allItems">The all items.</param>
        /// <returns>A list of string.</returns>
        public List<string> CreateDescriptionAndIDListOfParentNode(TreeModel current,
                                                                  List<TreeModel> allItems)
        {
            Parent.Add(current.Description);
            var childs = allItems.Where(c => c.ParentId == current.Id).ToList();
            if (childs.Count > 0)
            {
                childs.ForEach(x => {
                    CreateDescriptionAndIDListOfParentNode(x, allItems);
                });

            }
            return Parent;
        }

        /// <summary>
        /// Posts the entity.
        /// </summary>
        /// <param name="model">The model of the entity.</param>
        /// <returns>An ActionResult.</returns>
        /// <returns>An null if input parameters are not valid.</returns>
        public async Task<string> PostMessageSetup(DowntimeGlobalMessagesModel model)
        {
            using var trans = _globalMessageRepository.GetTransaction();
            try
            {
                var globalMasseagesList = _globalMessageRepository.Query(x => model.GlobalMessageIds.Contains(x.Id)).ToList();

                globalMasseagesList.ForEach(x => 
                {
                    x.DowntimeCategorySetupId = model.DowntimeCategorySetupId;

                    _globalMessageRepository.Update(x);
                });

                _globalMessageRepository.SaveChanges(UserName);

                // Commit transaction
                await trans.CommitAsync();

                return MsgKeys.UpdatedSuccessfully;
            }
            catch (Exception e)
            {
                trans.Rollback();

                // Log error message
                _logger.LogError(e, "{Message}: {Exception}", e.Message, e.ToString());

                throw;
            }
        }

        /// <summary>
        /// Updates the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <param name="model">The model of the entity.</param>
        /// <returns>A Task.</returns>
        /// <returns>Null if input parameters are invalid.</returns>
        public async Task<DowntimeMessageCategoryUpdateModel> PutListSetup(int id, DowntimeMessageCategoryUpdateModel model)
        {
            await using var trans = _repositoryMessageCategory.GetTransaction();
            try
            {
                var categoryEntity = _mapper.Map<DowntimeMessageCategoryEntity>(model);
                _repositoryMessageCategory.Update(categoryEntity);
                _repositoryMessageCategory.SaveChanges(UserName);

                //deleting previous organizations and adding new ones
                _repositoryOrganization.Delete(s => s.DowntimeMessageCategoryId == categoryEntity.Id);
                _repositoryOrganization.SaveChanges(UserName);

                //saving OrganizationIds list against DowntimeMessageCategory
                if (model.OrganizationIds != null && model.OrganizationIds.Count > 0)
                {
                    foreach (var organizationId in model.OrganizationIds)
                    {
                        DowntimeMessageOrganizationsEntity entityOrg = new()
                        {
                            OrganizationId = organizationId,
                            DowntimeMessageCategoryId = categoryEntity.Id
                        };

                        _repositoryOrganization.Insert(entityOrg);
                    }
                    _repositoryOrganization.SaveChanges(UserName);
                }

                DowntimeMessageCategoryUpdateModel response = _mapper.Map<DowntimeMessageCategoryUpdateModel>(categoryEntity);

                _logger.LogInformation("{DowntimeMessageCategoryEntity} updated with id: {DowntimeMessageCategoryEntityId}", nameof(DowntimeMessageCategoryEntity), categoryEntity.Id);

                trans.Commit();
                return response;
            }
            catch (Exception e)
            {
                trans.Rollback();

                // Log error message
                _logger.LogError(e, "{Message}: {Exception}", e.Message, e.ToString());

                throw;
            }
        }

        /// <summary>
        /// Updates the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <param name="model">The model of the entity.</param>
        /// <returns>A Task.</returns>
        /// <returns>Null if input parameters are invalid.</returns>
        public string DuplicateDowntimeCategoryTree(long oldDowntimeCategoryListId, long newDowntimeCategoryListId)
        {
            using var trans = _repositoryCategorySetup.GetTransaction();
            try
            {
                var DowntimeTreeList = _repositoryCategorySetup.Query(x => x.DowntimeMessageCategoryId == oldDowntimeCategoryListId).ToList();

                var roots = DowntimeTreeList.Where(x => x.ParentId == null).ToList();

                roots.ForEach(x =>
                {
                    CreateDuplicateTreeSetup(x, DowntimeTreeList, newDowntimeCategoryListId, null);
                });

                trans.Commit();
                return MsgKeys.UpdatedSuccessfully;
            }
            catch (Exception e)
            {
                trans.Rollback();

                // Log error message
                _logger.LogError(e, "{Message}: {Exception}", e.Message, e.ToString());

                throw;
            }
        }

        /// <summary>
        /// Creates the description and id list of current node.
        /// </summary>
        /// <param name="current">The current.</param>
        /// <param name="allItems">The all items.</param>
        /// <returns>A list of string.</returns>
        public void CreateDuplicateTreeSetup(DowntimeCategorySetupEntity current,
                                            List<DowntimeCategorySetupEntity> allItems,
                                            long downtimeCategoryListId,
                                            long? parentId)
        {
            var newSetup = new DowntimeCategorySetupEntity
            {
                Name = current.Name,
                DowntimeMessageCategoryId = downtimeCategoryListId
            };
            _repositoryCategorySetup.Insert(newSetup);
            _repositoryCategorySetup.SaveChanges(UserName);

            newSetup.SequenceId = newSetup.Id;
            newSetup.ParentId = parentId;

            _repositoryCategorySetup.Update(newSetup);
            _repositoryCategorySetup.SaveChanges(UserName);

            //Add key to Translation table if it not exist already
            _localizationsService.UpsertKey(newSetup.Id.ToString(), newSetup.Name, ScreenIds.DowntimeCategoryListScreenId);


            var childs = allItems.Where(c => c.ParentId == current.Id).ToList();
            if (childs.Count > 0)
            {
                childs.ForEach(x => {
                    CreateDuplicateTreeSetup(x, allItems, downtimeCategoryListId, newSetup.Id);
                });

            }
        }

        /// <summary>
        /// Updates the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <param name="model">The model of the entity.</param>
        /// <returns>A Task.</returns>
        /// <returns>Null if input parameters are invalid.</returns>
        public string PutMessageSetup(DowntimeCategoryGlobalMessagesModel model)
        {
            using var trans = _globalMessageRepository.GetTransaction();
            try
            {
                var globalMessage = _globalMessageRepository.GetFirstOrDefault(x => x.Id == model.GlobalMessageId);

                globalMessage.DowntimeCategorySetupId = model.DowntimeCategorySetupId;

                _globalMessageRepository.Update(globalMessage);

                _globalMessageRepository.SaveChanges(UserName);

                trans.Commit();
                return MsgKeys.UpdatedSuccessfully;
            }
            catch (Exception e)
            {
                trans.Rollback();

                // Log error message
                _logger.LogError(e, "{Message}: {Exception}", e.Message, e.ToString());

                throw;
            }
        }

        /// <summary>
        /// Deletes the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>An ActionResult.</returns>
        public string DeleteMessageSetup(int id)
        {
            var globalMessage = _globalMessageRepository.GetFirstOrDefault(x => x.Id == id);

            globalMessage.DowntimeCategorySetupId = null;

            _globalMessageRepository.Update(globalMessage);

            _globalMessageRepository.SaveChanges(UserName);

            return MsgKeys.DeletedSuccessfully;
        }

        /// <summary>
        /// Deletes the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>An ActionResult.</returns>
        public string Delete(int id)
        {
            var query = _repositoryMessageCategory.Query(x => x.Id == id)
                                                .Include(x => x.DowntimeCategorySetup)
                                                    .ThenInclude(x => x.GlobalMessages)
                                                            .FirstOrDefault();

            if (query == null) return MsgKeys.ObjectNotExists;

            var globalMessage = query.DowntimeCategorySetup.FirstOrDefault(x => x.GlobalMessages.Count > 0);

            if (globalMessage != null) return MsgKeys.ChildEntityExists;

            query.IsActive = false;
            _repositoryMessageCategory.SaveChanges(UserName);

            return MsgKeys.DeletedSuccessfully;
        }

        /// <summary>
        /// Delete multiple entities by their ids.
        /// </summary>
        /// <param name="model">The model containing ids of the entities.</param>
        /// <returns>Delete Response.</returns>
        /// <returns>Null, if model state is not valid.</returns>
        public DeleteResponse BulkDelete(BulkDeleteModel model)
        {
            var query = _repositoryMessageCategory.Query(x => model.Ids.Contains(Convert.ToInt32(x.Id)))
                                                  .Include(x => x.DowntimeCategorySetup)
                                                        .ThenInclude(x => x.GlobalMessages);

            var list = query.ToList();

            var associatedWithGolbalMessagesListIds = new List<long>();

            //Check who is associated with global messages
            list.ForEach(x =>
            {
                var globalMessage = x.DowntimeCategorySetup.FirstOrDefault(y => y.GlobalMessages.Count > 0);
                if(globalMessage != null)
                {
                    associatedWithGolbalMessagesListIds.Add(x.Id);
                }
            });

            //remove that category list who is associated with global messages
            list.RemoveAll(x => associatedWithGolbalMessagesListIds.Contains(x.Id));

            return MultiDelete(model.Ids.Count(), list);
        }

        /// <summary>
        /// Gets the delete response.
        /// </summary>
        /// <param name="total">The total items required to be deleted.</param>
        /// <param name="list">The list of items to be deleted.</param>
        /// <returns>Delete Response.</returns>
        /// <returns>Null, if the list is empty.</returns>
        private DeleteResponse MultiDelete(int total, List<DowntimeMessageCategoryEntity> list)
        {
            if (list.Count > 0)
            {
                list.ForEach(x => x.IsActive = false);

                _repositoryMessageCategory.SaveChanges(UserName);

                return new DeleteResponse
                {
                    Deleted = list.Count,
                    Total = total,
                    Ids = list.Select(x => Convert.ToInt32(x.Id)).ToArray()
                };
            }

            return null;
        }
        /// <summary>
        /// Delete all with respect to filter expression.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>An ActionResult.</returns>
        public DeleteResponse DeleteAll(QueryStringParams? queryStringParams)
        {
            _logger.LogInformation("Delete all DowntimeMessageCategoryEntity called with params: {QueryStringParams}", queryStringParams);

            var result = _repositoryMessageCategory.Get(_repositoryMessageCategory.Query()
                                                            .Include(x => x.DowntimeCategorySetup)
                                                                    .ThenInclude(x => x.GlobalMessages),
                                                            queryStringParams.FilterExpression);

            var total = result.List.Count();

            var list = result.List;

            var associatedWithGolbalMessagesListIds = new List<long>();

            //Check who is associated with global messages
            list.ForEach(x =>
            {
                var globalMessage = x.DowntimeCategorySetup.FirstOrDefault(y => y.GlobalMessages.Count > 0);
                if (globalMessage != null)
                {
                    associatedWithGolbalMessagesListIds.Add(x.Id);
                }
            });

            //remove that category list who is associated with global messages
            list.RemoveAll(x => associatedWithGolbalMessagesListIds.Contains(x.Id));

            return MultiDelete(total, list);
        }

        /// <summary>
        /// Move the record of global category One record UP by decrementing sequence Id.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="model"></param>
        /// <returns>A list of Global Category.</returns>
        public GenericResponse<List<TreeModel>> MoveUp(long id, DowntimeCategoryMoveAndDeleteModel model)
        {
            var list = new List<TreeModel>();

            TreeHelperFunctions.ConvertToList(list, model.Tree);

            var node = list.FirstOrDefault(x => x.Id == id);
            
            if (node != null)
            {
                var otherNode = list.FindAll(x => x.ParentId == node.ParentId && x.SequenceId < node.SequenceId)
                                    .OrderByDescending(x => x.SequenceId)
                                    .FirstOrDefault();

               
                if (otherNode != null)
                    SwapNodes(list, node, otherNode, model.DowntimeMessageCategoryId);
            }
            return new GenericResponse<List<TreeModel>>
            {
                Items = TreeHelperFunctions.BuildBranches(list, ScreenIds.DowntimeCategoryListScreenId)
            };
        }

        /// <summary>
        /// Use for swapping two nodes.
        /// </summary>
        /// <param name="tree"></param>
        /// <param name="node"></param>
        /// <param name="otherNode"></param>
        private void SwapNodes(List<TreeModel> tree, TreeModel node, TreeModel otherNode, long downtimeMessageCategoryId)
        {
            var index1 = tree.IndexOf(node);
            var index2 = tree.IndexOf(otherNode);

            tree[index1] = otherNode;
            tree[index2] = node;

            var nodeSqId = node.SequenceId;
            var otherNodeSqId = otherNode.SequenceId;
            node.SequenceId = otherNode.SequenceId;
            otherNode.SequenceId = nodeSqId;

            var ids = new List<long> { node.Id, otherNode.Id };

            var entities = _repositoryCategorySetup.Query(x => ids.Contains(x.Id)).ToList();

            var nodeEntity = entities.FirstOrDefault(x => x.Id == node.Id);

            var otherNodeEntity = entities.FirstOrDefault(x => x.Id == otherNode.Id);

            nodeEntity.SequenceId = otherNodeSqId;
            otherNodeEntity.SequenceId = nodeSqId;

            _repositoryCategorySetup.Update(nodeEntity);
            _repositoryCategorySetup.Update(otherNodeEntity);
            _repositoryCategorySetup.SaveChanges(UserName);

        }

        /// <summary>
        /// Move the record of global category One record DOWN by Incrementing sequence Id.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="model"></param>
        /// <returns>A list of Global Category.</returns>
        public GenericResponse<List<TreeModel>> MoveDown(long id, DowntimeCategoryMoveAndDeleteModel model)
        {
            var list = new List<TreeModel>();

            TreeHelperFunctions.ConvertToList(list, model.Tree);

            var node = list.FirstOrDefault(x => x.Id == id);
            if (node != null)
            {
                var otherNode = list.FindAll(x => x.ParentId == node.ParentId && x.SequenceId > node.SequenceId)
                                    .OrderBy(x => x.SequenceId)
                                    .FirstOrDefault();

                if (otherNode != null)
                    SwapNodes(list, node, otherNode, model.DowntimeMessageCategoryId);
            }
            return new GenericResponse<List<TreeModel>>
            {
                Items = TreeHelperFunctions.BuildBranches(list, ScreenIds.DowntimeCategoryListScreenId)
            };
        }

        /// <summary>
        /// Delete golabal category with the given Id.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="model"></param>
        /// <returns>A list of Global Category.</returns>
        public GenericResponse<List<TreeModel>> Delete(long id, DowntimeCategoryMoveAndDeleteModel model)
        {
            var response = new GenericResponse<List<TreeModel>>();

            var query = _repositoryCategorySetup.Query()
                                                 .Include(x => x.GlobalMessages)
                                                 .Where(x => x.Id == id);
            var entity = query.FirstOrDefault();

            // Not found
            if (entity == null)
            {
                response.Key = MsgKeys.ObjectNotExists;
                response.Type = MessageConstants.Error;
                response.Items = BuildTree(model.Tree, model.DowntimeMessageCategoryId);

                return response;
            }

            // Check if a message is linked or not
            if (entity.GlobalMessages.Count > 0)
            {
                response.Key = MsgKeys.ChildEntityExists;
                response.Type = MessageConstants.Error;
                response.Count = entity.GlobalMessages.Count;
                response.Items = BuildTree(model.Tree, model.DowntimeMessageCategoryId);

                return response;
            }

            // Shift children
            query = _repositoryCategorySetup.Query(x => x.ParentId == id);
            var children = query.ToList();

            // Delete in transaction
            using var trans = _repositoryCategorySetup.GetTransaction();
            try
            {
                // Hold parent id
                var parentId = entity.ParentId;

                // Delete Global Category
                _repositoryCategorySetup.Delete(id, false);

                // Update orphan children
                if (children.Count > 0)
                    children.ForEach(x => x.ParentId = parentId);

                // Save changes
                _repositoryCategorySetup.SaveChanges(UserName);

                // Commit transaction
                trans.Commit();

                // Send appropriate message
                if (children.Count > 0)
                {
                    response.Key = MsgKeys.SubNodesLevelUp;
                    response.Type = MessageConstants.Warning;
                }
                else
                {
                    response.Key = MsgKeys.DeletedSuccessfully;
                    response.Type = MessageConstants.Success;
                }

                // Build tree and return
                response.Items = BuildTree(model.Tree, model.DowntimeMessageCategoryId);

                // return response
                return response;
            }
            catch (Exception e)
            {
                // Rollback transaction
                trans.Rollback();

                // Log error message
                _logger.LogError(e, "{Message}: {Exception}", e.Message, e.ToString());

                throw;
            }
        }
    }
}
