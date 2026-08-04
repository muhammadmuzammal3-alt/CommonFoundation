import {
  postRequest,
  putRequest,
  getRequest,
  deleteRequest,
} from "../../../system/server-call";
import responseHandler from "../../../system/server-response-handler";

/**
 * The Service Points Service
 *
 * This is used for getting data from server and handling the business logic on that data
 */

// getting all items from server
function allItems(pageSize, pageIndex, sortBy, filterExpression, filterData) {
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
  filterData = filterData || btoa(JSON.stringify({}));

  if (filterExpression) {
    queryParam += `FilterExpression=${filterExpression}&`;
  }
  if (filterData) {
    queryParam += `FilterData=${filterData}&`;
  }
  return getRequest(`/api/v1/common/ServicePoints${queryParam}`, true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// adding a new item in db
function addItem(data) {
  return postRequest("/api/v1/common/ServicePoints", data).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// deleting the item
function deleteItem(id) {
  return deleteRequest(`/api/v1/common/ServicePoints/${id}`, true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function deleteMultiItems(data) {
  return postRequest("/api/v1/common/ServicePoints/BulkDelete", data).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// updating the item
function updateItem(id, data) {
  return postRequest(`/api/v1/common/ServicePoints/${id}`, data, true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function getAllServicePoints() {
  return getRequest("/api/v1/common/ServicePoints/all", true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function getServiceGroups(id) {
  return getRequest(
    `/api/v1/common/ServicePoints/ServicePointGroups/${id}`,
    true
  ).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// deleting all items
function deleteAllSelectedItems(data, regrex) {
  const filterExpression = regrex || btoa("isActive==true");

  const queryParam = `?filterExpression=${filterExpression}`;

  return deleteRequest(`/api/v1/common/ServicePoints${queryParam}`).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function multipleUpdateItem(userData) {
  return putRequest("/api/v1/common/ServicePoints/BulkUpdate", userData).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function getActivationHistory(id) {
  return getRequest(
    `/api/v1/common/ServicePoints/ActivationHistory/${id}`,
    true
  ).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function getAssociatedContact(id) {
  return getRequest(`/api/v1/common/ServicePoints/Contacts/${id}`, true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// exporting functions for other files
export const servicePointsService = {
  allItems,
  addItem,
  updateItem,
  deleteItem,
  deleteMultiItems,
  deleteAllSelectedItems,
  multipleUpdateItem,
  getServiceGroups,
  getAllServicePoints,
  getActivationHistory,
  getAssociatedContact,
};
