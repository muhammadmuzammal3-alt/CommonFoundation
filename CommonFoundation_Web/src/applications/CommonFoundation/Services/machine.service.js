import {
  postRequest,
  getRequest,
  deleteRequest,
  putRequest,
} from "../../../system/server-call";
import responseHandler from "../../../system/server-response-handler";

/**
 * The Machine Service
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
  return getRequest(`/api/v1/common/machines${queryParam}`, true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
// adding a new item in db
function addItem(data) {
  return postRequest("/api/v1/common/machines", data).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
// deleting the item
function deleteItem(id) {
  return deleteRequest(`/api/v1/common/machines/${id}`, true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
function deleteMultiItems(data) {
  return postRequest("/api/v1/common/Machines/BulkDelete", data).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
// updating the item
function updateItem(id, data) {
  return putRequest(`/api/v1/common/machines/${id}`, data, true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
function machineBulkUpdate(data) {
  return putRequest("/api/v1/common/machines/BulkUpdate", data, true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
function getAllMachines() {
  return getRequest("/api/v1/common/machines/all", true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
function getMachineDetail(id) {
  return getRequest(`/api/v1/common/machines/${id}`, true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
// deleting all items
function deleteAllSelectedItems(data, regrex) {
  const filterExpression = regrex || btoa("isActive==true");

  const queryParam = `?filterExpression=${filterExpression}`;

  return deleteRequest(`/api/v1/common/Machines${queryParam}`).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// adding a new item in db
function addBulkItems(data) {
  return postRequest("/api/v1/common/machines/BulkAdd", data).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// exporting functions for other files
export const machineService = {
  allItems,
  addItem,
  deleteItem,
  addBulkItems,
  deleteMultiItems,
  machineBulkUpdate,
  updateItem,
  getAllMachines,
  getMachineDetail,
  deleteAllSelectedItems,
};
