using CF.Auth.Api.Models;
using CF.Shared.Models.Privileges;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CF.Auth.Api.Services.impl
{
    /// <summary>
    /// Multiple Similar privileges merge factory.
    /// This factory class will merge privileges and returns distinct privileges based on the best available
    /// privilege setting.
    /// </summary>
    internal class PrivilegesMergeFactory
    {
        readonly List<RoleScreenModel> _screenList = new();

        /// <summary>
        /// Adds the role screen model to list
        /// </summary>
        /// <param name="model">The model.</param>
        internal void Add(RoleScreenModel model)
        {
            _screenList.Add(model);
        }

        /// <summary>
        /// Gets the merged role screen model list.
        /// </summary>
        /// <returns>A list of RoleScreenModelS.</returns>
        internal List<RoleScreenModel> GetMerged()
        {
            var list = new List<RoleScreenModel>();
            for (int i = 0; i < _screenList.Count; i++)
            {
                int screenId = _screenList[i].ScreenId;
                list.Add(MergeIdentical(_screenList.FindAll(x => x.ScreenId == screenId)));

                _screenList.RemoveAll(x => x.ScreenId == screenId);
                i = -1;
            }
            return list;
        }

        /// <summary>
        /// Merges the identical role screen models.
        /// </summary>
        /// <param name="list">The list.</param>
        /// <returns>A RoleScreenModel.</returns>
        private static RoleScreenModel MergeIdentical(List<RoleScreenModel> list)
        {
            // return if only 1 model in list.
            if (list.Count == 1) return list[0];

            // Hold 1st screen to start with.
            var model = list[0];

            // Merge Screen Priviliges.
            for (int i = 1; i < list.Count; i++)
            {
                model.ScreenPriviliges = GetBestScreenPrivilige(model.ScreenPriviliges, list[i].ScreenPriviliges);
            }

            // Merge Element Priviliges.
            if (model.ScreenPriviliges == 2/*Custom*/)
            {
                var elementsList = new List<RoleScreenElementModel>();
                foreach (var screen in from screen in list
                                       where screen.ScreenPriviliges == 2/*Custom*/
                                       select screen)
                {
                    foreach (var (element, existingElement) in from element in screen.ScreenElementPriviliges
                                                               let existingElement = elementsList.Find(x => x.ScreenElementId == element.ScreenElementId)
                                                               select (element, existingElement))
                    {
                        if (existingElement != null)
                            existingElement.Priviliges = GetBestElementPrivilige(existingElement.Priviliges, element.Priviliges);
                        else
                            elementsList.Add(element);
                    }
                }

                model.ScreenElementPriviliges = elementsList;
            }
            else //None or Admin
            {
                model.ScreenElementPriviliges = null;
            }
            return model;
        }

        /// <summary>
        /// Gets the best screen privilige.
        /// </summary>
        /// <param name="p1">The first privilige value.</param>
        /// <param name="p2">The second privilge value.</param>
        /// <returns>Privilige as int.</returns>
        private static int GetBestScreenPrivilige(int p1, int p2)
        {
            return p1 == 1 || p2 == 1 ? 1 : Math.Max(p1, p2);
        }

        /// <summary>
        /// Gets the best element privilige.
        /// </summary>
        /// <param name="p1">The first privilige value.</param>
        /// <param name="p2">The second privilge value.</param>
        /// <returns>Privilige as int.</returns>
        private static int GetBestElementPrivilige(int p1, int p2)
        {
            return p1 == 2 || p2 == 2 ? 2 : Math.Max(p1, p2);
        }
    }
}