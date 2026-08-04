import {
  getRequest,
  putRequest,
  postRequest,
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
  return getRequest(`/api/v1/tc/ServicePoints${queryParam}`, true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// updating the item
function updateItem(id, data) {
  return postRequest(`/api/v1/tc/ServicePoints/${id}`, data, true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
function getAllServicePoints() {
  return getRequest("/api/v1/tc/ServicePoints/all", true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
function getServiceGroups(id) {
  return getRequest(
    `/api/v1/tc/ServicePoints/ServicePointGroups/${id}`,
    true
  ).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function getMachineDetail(id) {
  return getRequest(`/api/v1/tc/machines/${id}`, true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function multipleUpdateItem(userData) {
  return putRequest("/api/v1/tc/ServicePoints/BulkUpdate", userData).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function getServicesRules(id) {
  return getRequest(`/api/v1/tc/ServicesAndRules/Services/${id}`, true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
function getAllActivationHistory(id) {
  return getRequest(
    `/api/v1/common/ServicePoints/ActivationHistory/${id}`,
    true
  ).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// exporting functions for other files
export const servicePointsService = {
  allItems,
  updateItem,
  multipleUpdateItem,
  getAllServicePoints,
  getServiceGroups,
  getMachineDetail,
  getServicesRules,
  getAllActivationHistory,
};
