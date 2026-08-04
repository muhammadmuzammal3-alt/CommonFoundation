import {
  postRequest,
  getRequest,
  deleteRequest,
  putRequest,
} from "../../../system/server-call";
import responseHandler from "../../../system/server-response-handler";

/**
 * The Alerts Setup Service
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
  return getRequest(`/api/v1/tc/Alert${queryParam}`, true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// adding a new item in db
function addItem(data) {
  return postRequest("/api/v1/tc/Alert", data).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// updating the item
function updateItem(id, data) {
  return putRequest(`/api/v1/tc/Alert/${id}`, data, true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// deleting the item
function deleteItem(id) {
  return deleteRequest(`/api/v1/tc/Alert/${id}`, true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function deleteMultiItems(data) {
  return postRequest("/api/v1/tc/Alert/BulkDelete", data).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// deleting all the item
function deleteAllSelectedItems(data, regrex, filterData) {
  const filterExpression = regrex || btoa("isActive==true");
  filterData = filterData || btoa(JSON.stringify({}));

  let queryParam = `?filterExpression=${filterExpression}&`;

  if (filterData) {
    queryParam += `FilterData=${filterData}&`;
  }

  return deleteRequest(`/api/v1/tc/Alert${queryParam}`).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function getAllTemplatesByOragnization(data) {
  return postRequest(
    "/api/v1/tc/Alert/allTemplatesByOrganizationIds",
    data
  ).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function getAlertModalDataById(id) {
  return getRequest(`/api/v1/tc/Alert/${id}`, true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function getReminderModalDataById(id) {
  return getRequest(`/api/v1/tc/Alert/Reminder/${id}`, true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// adding a new item in db
function addReminder(data) {
  return postRequest("/api/v1/tc/Alert/Reminder", data).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// updating the item
function updateReminder(id, data) {
  return putRequest(`/api/v1/tc/Alert/Reminder/${id}`, data, true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function getAllGlobalMessageWithOutInfo() {
  return getRequest("/api/v1/tc/GlobalMessages/allWithOutInfo", true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// exporting functions for other files
export const alertsSetupService = {
  allItems,
  addItem,
  updateItem,
  addReminder,
  updateReminder,
  deleteItem,
  deleteMultiItems,
  deleteAllSelectedItems,
  getAlertModalDataById,
  getReminderModalDataById,
  getAllTemplatesByOragnization,
  getAllGlobalMessageWithOutInfo,
};
