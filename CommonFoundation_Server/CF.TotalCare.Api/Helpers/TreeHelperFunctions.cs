using CF.Shared.Models.Helpers;
using CF.Shared.Models.Models.Base;
using CF.Shared.Services.Constants;
using CF.Shared.Services.Localizations;
using CF.TotalCare.Api.Models;
using CF.TotalCare.Domain.Entities;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CF.TotalCare.Api.Helpers
{
    /// <summary>
    /// The tree helper functions.
    /// </summary>
    public static class TreeHelperFunctions
    {
        private const int _tree_depth_limit = 10;

        /// <summary>
        /// Checks the duplicate name.
        /// </summary>
        /// <param name="description">The description.</param>
        /// <param name="nodeId">The node id.</param>
        /// <param name="parentNodeId">The parent node id.</param>
        /// <param name="list">The list.</param>
        /// <returns>A bool.</returns>
        public static bool CheckDuplicateName(string description, long? nodeId, long? parentNodeId, List<TreeModel> list)
        {
            var rootNode = FindRoot(parentNodeId != null ? parentNodeId.Value : nodeId.Value, list);
            return rootNode == null || 
                    (rootNode.Id != nodeId && string.Compare(rootNode.Description, description, true) == 0) || 
                    FindInBranch(description, nodeId ?? 0, rootNode.Id, list);
        }

        /// <summary>
        /// Finds the in branch.
        /// </summary>
        /// <param name="description">The description.</param>
        /// <param name="nodeId">The node id.</param>
        /// <param name="parentId">The parent id.</param>
        /// <param name="list">The list.</param>
        /// <returns>A bool.</returns>
        private static bool FindInBranch(string description, long nodeId, long parentId, List<TreeModel> list)
        {
            var childsList = list.FindAll(x => x.ParentId == parentId);
            if (childsList.FirstOrDefault(x => x.Id != nodeId && string.Compare(x.Description, description, true) == 0) != null)
                return true;

            foreach (var item in childsList)
                if (FindInBranch(description, nodeId, item.Id, list))
                    return true;

            return false;
        }

        /// <summary>
        /// Finds the root.
        /// </summary>
        /// <param name="nodeId">The node id.</param>
        /// <param name="list">The list.</param>
        /// <returns>A GlobalCategoryEntity.</returns>
        public static TreeModel FindRoot(long nodeId, List<TreeModel> list)
        {
            var node = list.FirstOrDefault(x => x.Id == nodeId);

            if (node != null && node.ParentId != null)
                return FindRoot(node.ParentId.Value, list);

            return node;
        }

        /// <summary>
        /// Fill the path of the complete list.
        /// </summary>
        /// <param name="list"></param>
        public static void UpdateCompleteName(List<TreeModel> list,int screenId)
        {
            list.ForEach(x => x.Path = BuildPath(x.ParentId, ILocalizationsService.CreateUniqueKey(x.Id.ToString(), screenId), list, screenId));
        }

        /// <summary>
        /// It build the tree and returns the complete path of each node of that tree.
        /// </summary>
        /// <param name="parentId"></param>
        /// <param name="description"></param>
        /// <param name="list"></param>
        /// <returns>A path as a string.</returns>
        public static string BuildPath(long? parentId, string description, List<TreeModel> list, int screenId)
        {
            if (parentId == null) return description;

            var names = new List<string>
            {
                description
            };

            int i = 0;
            do
            {
                var node = list.Where(x => x.Id == parentId.Value).FirstOrDefault();
                if (node == null)
                {
                    parentId = null;
                    break;
                }

                parentId = node.ParentId;
                names.Add(ILocalizationsService.CreateUniqueKey(node.Id.ToString(), screenId) + " > ");

                i++;
            } while (parentId != null && i < _tree_depth_limit);

            names.Reverse();

            var sb = new StringBuilder();
            names.ForEach(x => sb.Append(x));

            return sb.ToString();
        }

        /// <summary>
        /// COnverts tree into a list.
        /// </summary>
        /// <param name="list"></param>
        /// <param name="tree"></param>
        public static void ConvertToList(List<TreeModel> list, List<TreeModel> tree)
        {
            list.AddRange(tree);
            tree.ForEach(x =>
            {
                if (x.InverseParent != null && x.InverseParent.Count > 0)
                    ConvertToList(list, x.InverseParent);
            });
        }

        public static void UpdateIsOpen(List<TreeModel> tree, List<TreeModel> input, int screenId)
        {
            if (tree != null)
            {
                var list = new List<TreeModel>();

                ConvertToList(list, tree);

                input.ForEach(x =>
                {
                    var temp = list.FirstOrDefault(y => y.Id == x.Id);
                    x.IsOpen = temp != null && temp.IsOpen;
                    x.Description = ILocalizationsService.CreateUniqueKey(x.Id.ToString(), screenId);
                });
            }
        }

        /// <summary>
        /// It build branches.
        /// </summary>
        /// <param name="list"></param>
        /// <returns>List of roots of tree.</returns>
        public static List<TreeModel> BuildBranches(List<TreeModel> list, int screenId)
        {
            var roots = list.Where(i => i.ParentId == null).OrderBy(x => x.SequenceId).ToList();

            foreach (var root in roots)
                BuildBranches(root, list, screenId);

            return roots;
        }

        /// <summary>
        /// It build branches.
        /// </summary>
        /// <param name="current"></param>
        /// <param name="allItems"></param>
        /// <returns>List of roots of tree.</returns>
        private static List<TreeModel> BuildBranches(TreeModel current, List<TreeModel> allItems, int screenId)
        {
            var childs = allItems.Where(c => c.ParentId == current.Id).OrderBy(x => x.SequenceId).ToList();

            foreach (var child in childs)
            {
                child.Description = ILocalizationsService.CreateUniqueKey(child.Id.ToString(), screenId);
                child.InverseParent = BuildBranches(child, allItems, screenId);
            }
               
            current.InverseParent = childs.ToList();

            return childs;
        }

        private static List<long>  FindAllChildren(GlobalCategoryEntity current,
                                                     List<GlobalCategoryEntity> allItems, List<long> allNodesIds)
        {
            var childs = allItems.Where(c => c.ParentId == current.Id).ToList();
            allNodesIds.Add(current.Id);
            allNodesIds = allNodesIds.Distinct().ToList();
            if (childs.Count > 0)
            {
                childs.ForEach(x => {
                    allNodesIds.AddRange(FindAllChildren(x, allItems, allNodesIds));
                });

            }
            return allNodesIds;
        }

        public static List<long> FindNodes(List<GlobalCategoryEntity> list, FilterDataModelBase model)
        {

            var allNodesIds = new List<long>();

            model.Ids.ForEach(x =>
            {
                var currentNode = list.Where(y => y.Id == x).FirstOrDefault();
                var currentNodeIds = new List<long>();
                if (currentNode != null)
                    allNodesIds.AddRange(FindAllChildren(currentNode, list, currentNodeIds));
            });

            var justLeaves = new List<long>();

            var parents = list.Where(x => x.ParentId != null).Select(x => x.ParentId);
            var children = list.Where(x => !parents.Contains(x.Id)).ToList();

            allNodesIds.ForEach(x =>
            {
                justLeaves.Add(children
                                    .Where(y => y.Id == x)
                                    .Select(y => y.Id).FirstOrDefault());
            });

            justLeaves.RemoveAll(x => x.Equals(0));
            return justLeaves;

        }

        /// <summary>
        /// Duplicate tree list
        /// </summary>
        /// <param name="treeAsList">The tree as list.</param>
        /// <param name="persistEntityCallback">The call back function to save entity in database.</param>
        public static void DuplicateTreeList(List<TreeModel> treeAsList, Func<TreeModel, long> persistEntityCallback)
        {
            var oldToNewIdMap = new Dictionary<long, long>();
            foreach (var node in treeAsList)
            {
                if (!oldToNewIdMap.ContainsKey(node.Id))
                {
                    var newNodeId = DuplicateBranch(treeAsList, persistEntityCallback, oldToNewIdMap, node);
                    oldToNewIdMap.Add(node.Id, newNodeId);
                }
            }
        }

        /// <summary>
        /// Duplicates a tree's branch
        /// A recursive function that duplicates a branch of a tree
        /// </summary>
        /// <param name="treeAsList">The tree as list.</param>
        /// <param name="persistEntityCallback">The call back function to save entity in database.</param>
        /// <param name="oldToNewIdMap">Dictionary that contains old </param>
        /// <param name="node"></param>
        /// <returns></returns>
        private static long DuplicateBranch(List<TreeModel> treeAsList, Func<TreeModel, long> persistEntityCallback, Dictionary<long, long> oldToNewIdMap, TreeModel node)
        {
            var parentId = node.ParentId;
            if (parentId != null)
            {
                if (oldToNewIdMap.ContainsKey(node.ParentId.Value))
                {
                    parentId = oldToNewIdMap[node.ParentId.Value];
                }
                else
                {
                    var parentNode = treeAsList.FirstOrDefault(x => x.Id == node.ParentId.Value);
                    parentId = DuplicateBranch(treeAsList, persistEntityCallback, oldToNewIdMap, parentNode);
                }
            }
            node.ParentId = parentId;
            return persistEntityCallback(node);
        }
    }
}
