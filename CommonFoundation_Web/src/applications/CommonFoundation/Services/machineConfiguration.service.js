import {
  postRequest,
  getRequest,
  deleteRequest,
  putRequest,
} from "../../../system/server-call";
import responseHandler from "../../../system/server-response-handler";

/**
 * The Machine Configuration Service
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
  return getRequest(`/api/v1/common/Configurations${queryParam}`, true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// adding a new item in db
function addItem(data) {
  return postRequest("/api/v1/common/Configurations", data).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// deleting the item
function deleteItem(id) {
  return deleteRequest(`/api/v1/common/Configurations/${id}`, true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function deleteMultiItems(data) {
  return postRequest("/api/v1/common/Configurations/BulkDelete", data).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// updating the item
function updateItem(id, data) {
  return putRequest(`/api/v1/common/Configurations/${id}`, data, true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
function allMachineConfigurations() {
  return getRequest("/api/v1/common/Configurations/all", true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
// deleting all items
function deleteAllSelectedItems(data, regrex) {
  const filterExpression = regrex || btoa("isActive==true");

  const queryParam = `?filterExpression=${filterExpression}`;

  return deleteRequest(`/api/v1/common/Configurations${queryParam}`).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
function getMachineConfigurationPeripherals(id) {
  return getRequest(
    `/api/v1/common/Configurations/peripherals/${id}`,
    true
  ).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
function getMachineModelPeripheral(id) {
  return getRequest(`/api/v1/common/MachineModelPeripherals/${id}`, true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
function getMachineConfigurationImages(id) {
  return getRequest(`/api/v1/common/Configurations/images/${id}`, true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
function getMachineConfigurationDetail(id) {
  return getRequest(`/api/v1/common/Configurations/${id}`, true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
function getAllMachineConfigurationImages(id) {
  return getRequest(
    `/api/v1/common/Configurations/images/all/${id}`,
    true
  ).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
// exporting functions for other files
export const machineConfigurationService = {
  allItems,
  addItem,
  deleteItem,
  updateItem,
  deleteMultiItems,
  allMachineConfigurations,
  deleteAllSelectedItems,
  getMachineConfigurationPeripherals,
  getMachineModelPeripheral,
  getMachineConfigurationImages,
  getMachineConfigurationDetail,
  getAllMachineConfigurationImages,
};
