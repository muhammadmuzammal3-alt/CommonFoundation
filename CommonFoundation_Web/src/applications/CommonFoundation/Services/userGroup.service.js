import {
  postRequest,
  getRequest,
  deleteRequest,
  putRequest,
} from "../../../system/server-call";
import responseHandler from "../../../system/server-response-handler";

/**
 * The User Groups Service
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
  return getRequest(`/api/v1/user/usergroups${queryParam}`, true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// adding a new item in db
function addItem(data) {
  return postRequest("/api/v1/user/usergroups", data).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// deleting the item
function deleteItem(id) {
  return deleteRequest(`/api/v1/user/usergroups/${id}`, true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
function deleteMultiItems(data) {
  return postRequest("/api/v1/user/UserGroups/BulkDelete", data).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// updating the item
function updateItem(id, data) {
  return putRequest(`/api/v1/user/usergroups/${id}`, data, true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
function allUserGroups() {
  return getRequest("/api/v1/user/usergroups/all", true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
function multipleUpdateItem(userData) {
  return putRequest("/api/v1/user/usergroups/bulkupdate", userData).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// deleting all items
function deleteAllSelectedItems(data, regrex) {
  const filterExpression = regrex || btoa("isActive==true");

  const queryParam = `?filterExpression=${filterExpression}`;

  return deleteRequest(`/api/v1/user/UserGroups${queryParam}`).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
// update all selected items
function UpdateAllSelectedItems(userData, gridState) {
  const regrex = gridState.filterExpression
    ? gridState.filterExpression
    : btoa("isActive==true");

  const queryParam = `?filterExpression=${regrex}`;
  return postRequest(
    `/api/v1/user/UserGroups/BulkUpdate${queryParam}`,
    userData
  ).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function getAssociatedUsers(id) {
  return getRequest(`/api/v1/user/UserGroups/Users/${id}`, true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
function getAssociatedServiceGroups(id) {
  return getRequest(
    `/api/v1/user/UserGroups/ServicePointGroups/${id}`,
    true
  ).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
// exporting functions for other files
export const userGroupService = {
  allItems,
  addItem,
  deleteItem,
  deleteMultiItems,
  updateItem,
  allUserGroups,
  multipleUpdateItem,
  deleteAllSelectedItems,
  UpdateAllSelectedItems,
  getAssociatedUsers,
  getAssociatedServiceGroups,
};
