using AutoMapper;
using CF.Domain.Core.Helpers;
using CF.Domain.Core.Repository;
using CF.Domain.Core.Repository.impl;
using CF.EventBus.RabbitMQ.Event;
using CF.EventBus.RabbitMQ.Sender;
using CF.Shared.Models;
using CF.Shared.Models.Constants;
using CF.Shared.Mvc.Resources;
using CF.Shared.Services.CacheMemory;
using CF.Shared.Services.Constants;
using CF.Shared.Services.Helpers;
using CF.Shared.Services.Localizations;
using CF.TotalCare.Api.Helpers;
using CF.TotalCare.Api.Models;
using CF.TotalCare.Api.Services.BulidCacheMemory;
using CF.TotalCare.Domain.Database;
using CF.TotalCare.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CF.TotalCare.Api.Services.GlobalCategory.Impl
{
    /// <summary>
    /// Implementation of Global category service.
    /// </summary>
    public class GlobalCategoryService : BaseService, IGlobalCategoryService
    {
        private readonly IMapper _mapper;
        private readonly ILogger<GlobalCategoryService> _logger;
        private readonly ICustomEntityRepository<GlobalCategoryEntity> _globalCategoryRepository;
        private readonly ICustomEntityRepository<GlobalMessageEntity> _globalMessageRepository;
        private readonly ICacheMemoryBuilder _cache;
        private readonly ILocalizationsService _localizationsService;

        private List<string> dict = new List<string>();
        private List<string> Parent = new List<string>();

        /// <summary>
        /// Instantiating message Global Category Entity repository,
        /// Global Message Entity repository
        /// and sending event in rabbitMQ in after save.
        /// </summary>
        /// <param name="mapper"></param>
        /// <param name="sender"></param>
        /// <param name="context"></param>
        /// <param name="logger"></param>
        /// <param name="httpContext"></param>
        public GlobalCategoryService(IMapper mapper,
                                      IEventSender sender,
                                      TotalCareContext context,
                                      IHttpContextAccessor httpContext,
                                      ILogger<GlobalCategoryService> logger,
                                      ICacheMemoryBuilder cache,
                                      ILocalizationsService localizationsService) : base(httpContext)
        {
            _globalCategoryRepository = new CustomEntityRepository<GlobalCategoryEntity>(context);
            _globalMessageRepository = new CustomEntityRepository<GlobalMessageEntity>(context);

            ((CustomEntityRepository<GlobalMessageEntity>)_globalMessageRepository).AfterSave =
            ((CustomEntityRepository<GlobalCategoryEntity>)_globalCategoryRepository).AfterSave = (logs) =>
            {
                sender.SendEvent(new MQEvent<List<AuditEntry>>("audit_event", (List<AuditEntry>)logs));
            };

            _mapper = mapper;
            _logger = logger;
            _cache = cache;
            dict = new List<string>();
            Parent = new List<string>();

            _localizationsService = localizationsService;
        }

        /// <summary>
        /// Add a global category.
        /// </summary>
        /// <param name="model"></param>
        /// <returns>Generic response which contains added global category.</returns>
        public GenericResponse<List<TreeModel>> Post(GlobalCategoryAddModel model)
        {
            if (IsNameAlreadyUsed(null, model.ParentId, model.Description))
                return new GenericResponse<List<TreeModel>>
                {
                    Key = MsgKeys.RecordWithSameNameExists,
                    Type = MessageConstants.Error
                };

            var globalCategory = _mapper.Map<GlobalCategoryEntity>(model);

            // Associate messages with new leaf (if any)
            List<GlobalMessageEntity> msgsList = new();

            if (model.ParentId != null)
            {
                var query = _globalCategoryRepository.Query(x => x.Id == model.ParentId.Value)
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

            using var trans = _globalCategoryRepository.GetTransaction();
            try
            {
                _globalCategoryRepository.Insert(globalCategory);
                _globalCategoryRepository.SaveChanges(UserName);

                globalCategory.SequenceId = globalCategory.Id;

                _globalCategoryRepository.Update(globalCategory);   
                _globalCategoryRepository.SaveChanges(UserName);

                var response = new GenericResponse<List<TreeModel>>();

                if (msgsList.Count > 0)
                {
                    msgsList.ForEach(x => x.GlobalCategoryId = globalCategory.Id);
                    _globalMessageRepository.SaveChanges(UserName);

                    response.Key = MsgKeys.MsgsWillBeShifted;
                    response.Type = MessageConstants.Info;
                }

                //Add key to Translation table if it not exist already
                _localizationsService.UpsertKey(globalCategory.Id.ToString(), model.Description, ScreenIds.GlobalCategoriesScreenId);

                // Commit transaction
                trans.Commit();

                //Refresh global category and messages cache.
                //_cache.SetGlobalCategoryCache(globalCategory);

                response.Items = BuildTree(model.Tree);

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

        /// <summary>
        /// Are the name already used.
        /// </summary>
        /// <param name="nodeId">The node id.</param>
        /// <param name="parentId">The parent node id.</param>
        /// <param name="description">The description.</param>
        /// <returns>A bool.</returns>
        private bool IsNameAlreadyUsed(long? nodeId, long? parentId, string description) 
        {
            var list = _mapper.Map<List<TreeModel>>(_globalCategoryRepository.Query().AsNoTracking().ToList());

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
        /// Creates the description and id list of current node.
        /// </summary>
        /// <param name="current">The current.</param>
        /// <param name="allItems">The all items.</param>
        /// <returns>A list of string.</returns>
        private List<string> CreateDescriptionAndIDListOfCurrentNode(TreeModel current,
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
        private List<string> CreateDescriptionAndIDListOfParentNode(TreeModel current,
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
        /// Get all global categories in tree form.
        /// </summary>
        /// <returns>A tree of global categories.</returns>
        public GenericResponse<List<TreeModel>> Get()
        {
            return new GenericResponse<List<TreeModel>>
            {
                
                Items = BuildTree(null)
            };
        }

        /// <summary>
        /// Update a global category.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="model"></param>
        /// <returns>Generic response which contains updated global category.</returns>
        public GenericResponse<List<TreeModel>> Put(GlobalCategoryUpdateModel model)
        {
            if (IsNameAlreadyUsed(model.Id, model.ParentId, model.Description))
                return new GenericResponse<List<TreeModel>>
                {
                    Key = MsgKeys.RecordWithSameNameExists,
                    Type = MessageConstants.Error,
                    Items = model.Tree
                };

            var globalCategory = _mapper.Map<GlobalCategoryEntity>(model);

            globalCategory.IsActive = true;

            if (model.SequenceId <= 0) model.SequenceId = model.Id;

            //Add key to Translation table if it not exist already
            _localizationsService.UpsertKey(model.Id.ToString(), model.Description, ScreenIds.GlobalCategoriesScreenId);

            _globalCategoryRepository.Update(globalCategory);
            _globalCategoryRepository.SaveChanges(UserName);

            //Refresh global category and messages cache.
            //_cache.SetGlobalCategoryCache(globalCategory);

            return new GenericResponse<List<TreeModel>>
            {
                Key = MsgKeys.UpdatedSuccessfully,
                Type = MessageConstants.Info,
                Items = BuildTree(model.Tree)
            };
        }

        /// <summary>
        /// Change Parent of a global category.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="model"></param>
        /// <returns>Generic response which contains Changed Parent global category.</returns>
        public GenericResponse<List<TreeModel>> ChangeParent(GlobalCategoryUpdateModel model)
        {

            //Get GlobalCategoryEntity of Moving Node From Database
            var entity1 = _globalCategoryRepository.Query(x => x.Id == model.Id).SingleOrDefault();
            var entity = _mapper.Map<TreeModel>(entity1);

            //List of global category
            var listOfGlobalCategory = _mapper.Map<List<TreeModel>>(_globalCategoryRepository.Query().AsNoTracking().ToList());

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

            if (entity1.ParentId == null)
            {
                var childs = _globalCategoryRepository.Query(c => c.ParentId == entity1.Id).ToList();

                if (childs.Count > 0)
                {
                    childs.ForEach(x => {
                        x.ParentId = null;
                        _globalCategoryRepository.Update(x);
                        //_cache.SetGlobalCategoryCache(x);
                    });

                }
            }

            entity1.IsActive = true;
            entity1.ParentId = model.ParentId;

            if (model.SequenceId <= 0) entity1.SequenceId = entity1.Id;

            _globalCategoryRepository.Update(entity1);
            _globalCategoryRepository.SaveChanges(UserName);

            //Refresh global category and messages cache.
            //_cache.SetGlobalCategoryCache(entity1);

            return new GenericResponse<List<TreeModel>>
            {
                Key = MsgKeys.UpdatedSuccessfully,
                Type = MessageConstants.Info,
                Items = BuildTree(null)
            };
        }

        /// <summary>
        /// Delete golabal category with the given Id.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="model"></param>
        /// <returns>A list of Global Category.</returns>
        public GenericResponse<List<TreeModel>> Delete(long id, GlobalCategoryMoveAndDeleteModel model)
        {
            var response = new GenericResponse<List<TreeModel>>();

            var query = _globalCategoryRepository.Query()
                                                 .Include(x => x.GlobalMessages)
                                                 .Where(x => x.Id == id);
            var entity = query.FirstOrDefault();

            // Not found
            if (entity == null)
            {
                response.Key = MsgKeys.ObjectNotExists;
                response.Type = MessageConstants.Error;
                response.Items = BuildTree(model.Tree);

                return response;
            }
            
            // Check if a message is linked or not
            if (entity.GlobalMessages.Count > 0)
            {
                response.Key = MsgKeys.ChildEntityExists;
                response.Type = MessageConstants.Error;
                response.Count = entity.GlobalMessages.Count;
                response.Items = BuildTree(model.Tree);

                return response;
            }

            // Shift children
            query = _globalCategoryRepository.Query(x => x.ParentId == id);
            var children = query.ToList();

            // Delete in transaction
            using var trans = _globalCategoryRepository.GetTransaction();
            try
            {
                // Hold parent id
                var parentId = entity.ParentId;

                // Delete Global Category
                _globalCategoryRepository.Delete(id, false);

                // Update orphan children
                if (children.Count > 0)
                    children.ForEach(x => x.ParentId = parentId);

                // Save changes
                _globalCategoryRepository.SaveChanges(UserName);

                // Commit transaction
                trans.Commit();

                //Refresh global category and messages cache.
                //_cache.SetGlobalCategoryCache(entity, true);

                //set cache for orphan children
                //if (children.Count > 0)
                //    children.ForEach(x => 
                //    {
                //        _cache.SetGlobalCategoryCache(x, false);
                //    });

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
                response.Items = BuildTree(model.Tree);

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

        /// <summary>
        /// Gets the active leaves of the tree.
        /// </summary>
        /// <returns>A list of global categories.</returns>
        public GenericResponse<List<TreeModel>> GetLeaves()
        {
            var list = _mapper.Map<List<TreeModel>>(GetGlobalCatagoryListByCheckingCacheMemory());

            var parents = list.Where(x => x.ParentId != null).Select(x => x.ParentId);
            var children = list.Where(x => !parents.Contains(x.Id));

            var leaves = children.Select(x => _mapper.Map<TreeModel>(x)).ToList();

            leaves.ForEach(x => x.Path = TreeHelperFunctions.BuildPath(x.ParentId, x.Description, list, ScreenIds.GlobalCategoriesScreenId));

            return new GenericResponse<List<TreeModel>>
            {
                Items = leaves
            };
        }

        /// <summary>
        /// This function Builds a tree of the list of Global Categories.
        /// </summary>
        /// <param name="tree"></param>
        /// <returns>A list of global categories.</returns>
        private List<TreeModel> BuildTree(List<TreeModel> tree)
        {
            var list = _mapper.Map<List<TreeModel>>(GetGlobalCatagoryListByCheckingCacheMemory());
            
            TreeHelperFunctions.UpdateCompleteName(list, ScreenIds.GlobalCategoriesScreenId);
            TreeHelperFunctions.UpdateIsOpen(tree, list, ScreenIds.GlobalCategoriesScreenId);

            var roots = TreeHelperFunctions.BuildBranches(list, ScreenIds.GlobalCategoriesScreenId);

            //returning key in description
            roots.ForEach(x => x.Description = ILocalizationsService.CreateUniqueKey(x.Id.ToString(), ScreenIds.GlobalCategoriesScreenId));

            return roots;
        }

        /// <summary>
        /// This function Get list of Global Categories From Cache Memory or from Database if not found in cache.
        /// </summary>
        /// <param name="tree"></param>
        /// <returns>A list of global categories.</returns>
        private List<GlobalCategoryModel> GetGlobalCatagoryListByCheckingCacheMemory()
        {
            List<GlobalCategoryModel> list;
            //Get List From Cache Memory
            //var checklistInCacheMemory = _cache.GetValue<List<GlobalCategoryEntity>>();

            var checklistInCacheMemory = _cache.GetGlobalCategoryList();
            //Then Convert into List<GlobalCatagoryModel> 
            list = checklistInCacheMemory.Select(x => _mapper.Map<GlobalCategoryModel>(x)).ToList();
            return list;
        }

        /// <summary>
        /// Move the record of global category One record UP by decrementing sequence Id.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="model"></param>
        /// <returns>A list of Global Category.</returns>
        public GenericResponse<List<TreeModel>> MoveUp(long id, GlobalCategoryMoveAndDeleteModel model)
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
                    SwapNodes(list, node, otherNode);
            }
            return new GenericResponse<List<TreeModel>>
            {
                Items = TreeHelperFunctions.BuildBranches(list, ScreenIds.GlobalCategoriesScreenId)
            };
        }

        /// <summary>
        /// Use for swapping two nodes.
        /// </summary>
        /// <param name="tree"></param>
        /// <param name="node"></param>
        /// <param name="otherNode"></param>
        private void SwapNodes(List<TreeModel> tree, TreeModel node, TreeModel otherNode)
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

            var entities = _globalCategoryRepository.Query(x => ids.Contains(x.Id)).ToList();

            var nodeEntity = entities.FirstOrDefault(x => x.Id == node.Id);

            var otherNodeEntity = entities.FirstOrDefault(x => x.Id == otherNode.Id);

            nodeEntity.SequenceId = otherNodeSqId;
            otherNodeEntity.SequenceId = nodeSqId;

            _globalCategoryRepository.Update(nodeEntity);
            _globalCategoryRepository.Update(otherNodeEntity);
            _globalCategoryRepository.SaveChanges(UserName);

            //Refresh global category and messages cache.
            //_cache.SetGlobalCategoryCache(nodeEntity);
            //_cache.SetGlobalCategoryCache(otherNodeEntity);
        }

        /// <summary>
        /// Move the record of global category One record DOWN by Incrementing sequence Id.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="model"></param>
        /// <returns>A list of Global Category.</returns>
        public GenericResponse<List<TreeModel>> MoveDown(long id, GlobalCategoryMoveAndDeleteModel model)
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
                    SwapNodes(list, node, otherNode);
            }
            return new GenericResponse<List<TreeModel>>
            {
                Items = TreeHelperFunctions.BuildBranches(list, ScreenIds.GlobalCategoriesScreenId)
            };
        }

    }
}
