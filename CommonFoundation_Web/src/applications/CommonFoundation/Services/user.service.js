/* eslint-disable no-param-reassign */
import {
  postRequest,
  getRequest,
  deleteRequest,
  putRequest,
} from "../../../system/server-call";
import responseHandler from "../../../system/server-response-handler";

/**
 * The User Service
 *
 * This is used for getting data from server and handling the business logic on that data
 */

// getting all items from server
function allItems(pageSize = 5, pageIndex = 1, sortBy, filterExpression) {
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

  filterExpression = filterExpression || btoa("isActive==true");

  if (filterExpression) {
    queryParam += `FilterExpression=${filterExpression}&`;
  }
  return getRequest(`/api/v1/user/users${queryParam}`, true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
// adding a new item in db
function addItem(userData) {
  return postRequest("/api/v1/user/users", userData).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// deleting the item
function deleteItem(id) {
  return deleteRequest(`/api/v1/user/users/${id}`, true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
// deleting the item
function deleteMultiItems(data) {
  return postRequest("/api/v1/user/Users/BulkDelete", data).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// deleting the item
function deleteAllSelectedItems(data, regrex) {
  regrex = regrex || btoa("isActive==true");

  const queryParam = `?filterExpression=${regrex}`;

  return deleteRequest(`/api/v1/user/Users${queryParam}`).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// updating the item
function updateItem(id, userData) {
  return putRequest(`/api/v1/user/users/${id}`, userData, true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
function multipleUpdateItem(userData) {
  return putRequest("/api/v1/user/users/bulkUpdate", userData).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
function getAllUsers() {
  return getRequest("/api/v1/user/users/all", true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
function UpdateAllSelectedItems(userData, gridState) {
  const regrex = gridState.filterExpression
    ? gridState.filterExpression
    : btoa("isActive==true");

  const queryParam = `?filterExpression=${regrex}`;
  return postRequest(
    `/api/v1/user/users/bulkUpdate${queryParam}`,
    userData
  ).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function addRoles(id, userData) {
  return postRequest(`/api/v1/user/Users/Roles/${id}`, userData, true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
function getRoles(id) {
  return getRequest(`/api/v1/user/Users/Roles/${id}`, true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
// filtering the item
function filterItem(userData) {
  return postRequest("/v1/users/filter", userData, true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function getAssociatedUserGroups(id) {
  return getRequest(`/api/v1/user/Users/Groups/${id}`, true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
// exporting functions for other files
export const userService = {
  allItems,
  addItem,
  deleteItem,
  deleteMultiItems,
  addRoles,
  updateItem,
  getAllUsers,
  multipleUpdateItem,
  filterItem,
  getRoles,
  deleteAllSelectedItems,
  UpdateAllSelectedItems,
  getAssociatedUserGroups,
};
