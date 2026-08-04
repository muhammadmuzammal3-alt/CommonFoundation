import {
  postRequest,
  getRequest,
  deleteRequest,
  putRequest,
} from "../../../system/server-call";
import responseHandler from "../../../system/server-response-handler";

/**
 * The Global Messages Service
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
  return getRequest(`/api/v1/tc/GlobalMessages${queryParam}`, true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// adding a new item in db
function addItem(data) {
  return postRequest("/api/v1/tc/GlobalMessages", data).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// deleting the item
function deleteItem(id) {
  return deleteRequest(`/api/v1/tc/GlobalMessages/${id}`, true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
function deleteMultiItems(data) {
  return postRequest("/api/v1/tc/GlobalMessages/BulkDelete", data).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
// updating the item
function updateItem(id, data) {
  return putRequest(`/api/v1/tc/GlobalMessages/${id}`, data, true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function multipleUpdateItem(userData) {
  return putRequest("/api/v1/tc/GlobalMessages/BulkUpdate", userData).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function updateAllSelectedItems(userData, gridState) {
  const regrex = gridState.filterExpression
    ? gridState.filterExpression
    : btoa("isActive==true");

  const queryParam = `?filterExpression=${regrex}`;
  return postRequest(
    `/api/v1/tc/GlobalMessages/BulkUpdate${queryParam}`,
    userData
  ).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// deleting all the item
function deleteAllSelectedItems(data, regrex) {
  const filterExpression = regrex || btoa("isActive==true");

  const queryParam = `?filterExpression=${filterExpression}`;

  return deleteRequest(`/api/v1/tc/GlobalMessages${queryParam}`).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
function allGlobalMessages() {
  return getRequest("/api/v1/tc/GlobalMessages/all", true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function getAllClosingGlobalMessages() {
  return getRequest(
    "/api/v1/tc/MessageCatalogueConfiguration/Allmsgs",
    true
  ).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function getAllColours() {
  return getRequest("/api/v1/tc/GlobalMessages/allcolours", true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
// exporting functions for other files
export const globalMessagesService = {
  allItems,
  addItem,
  deleteItem,
  deleteMultiItems,
  updateItem,
  multipleUpdateItem,
  updateAllSelectedItems,
  deleteAllSelectedItems,
  allGlobalMessages,
  getAllClosingGlobalMessages,
  getAllColours,
};
