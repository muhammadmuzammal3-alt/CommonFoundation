import {
  postRequest,
  getRequest,
  deleteRequest,
  putRequest,
} from "../../../system/server-call";
import responseHandler from "../../../system/server-response-handler";

/**
 * The Role Service
 *
 * This is used for getting data from server and handling the business logic on that data
 */

// getting all items from server
function allItems(pageSize, pageIndex, sortBy, filterExpression) {
  let queryParam = "?";
  if (pageSize) {
    queryParam += `PageSize=${pageSize}&`;
  }
  if (pageIndex) {
    queryParam += `PageNumber=${pageIndex}&`;
  }
  if (sortBy && sortBy[0]) {
    queryParam += `OrderBy=${sortBy[0].id} ${sortBy[0].desc ? "desc" : ""} &`;
  }
  // eslint-disable-next-line no-param-reassign
  filterExpression = filterExpression || btoa("isActive==true");
  if (filterExpression) {
    queryParam += `FilterExpression=${filterExpression}&`;
  }
  return getRequest(`/api/v1/user/Roles${queryParam}`, true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// adding a new item in db
function addItem(data) {
  return postRequest("/api/v1/user/Roles", data).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// deleting the item
function deleteItem(id) {
  return deleteRequest(`/api/v1/user/Roles/${id}`, true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
function deleteMultiItems(data) {
  return postRequest("/api/v1/user/Roles/BulkDelete", data).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
// updating the item
function updateItem(id, data) {
  return putRequest(`/api/v1/user/Roles/${id}`, data, true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
function allScreenItems() {
  return getRequest("/api/v1/user/Screens/allPrivileges").then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
function allScreenItemsByRoleId(id) {
  return getRequest(`/api/v1/user/RoleScreens/${id}`).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
function addScreenToRoles(id, data) {
  return postRequest(`/api/v1/user/RoleScreens/BulkInsert/${id}`, data).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
function allScreenElementsByScreenId(sId) {
  return getRequest(`/api/v1/user/Screens/Elements/${sId}`).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
function getElementsItemsByScreenId(rId, sId) {
  return getRequest(`/api/v1/user/RoleScreens/Elements/${rId}/${sId}`).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
function addElementsToScreen(rId, sId, data) {
  return postRequest(
    `/api/v1/user/RoleScreens/Elements/BulkInsert/${rId}/${sId}`,
    data
  ).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
// deleting the item
function deleteAllSelectedItems(data, regrex) {
  const filterExpression = regrex || btoa("isActive==true");

  const queryParam = `?filterExpression=${filterExpression}`;

  return deleteRequest(`/api/v1/user/Roles${queryParam}`).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
function addColumnsPriviligesToRole(data) {
  return postRequest(`/api/v1/user/ColPrivileges`, data).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
function getAllColumnsByScreenId(rId, sId) {
  return getRequest(`/api/v1/user/ColPrivileges/${rId}/${sId}`).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function allRoles() {
  return getRequest("/api/v1/user/Roles/all", true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
// exporting functions for other files
export const roleService = {
  allRoles,
  allItems,
  addItem,
  deleteItem,
  deleteMultiItems,
  updateItem,
  allScreenItems,
  allScreenItemsByRoleId,
  addScreenToRoles,
  getElementsItemsByScreenId,
  allScreenElementsByScreenId,
  addElementsToScreen,
  deleteAllSelectedItems,
  addColumnsPriviligesToRole,
  getAllColumnsByScreenId,
};
