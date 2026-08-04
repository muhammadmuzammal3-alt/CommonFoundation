import {
  postRequest,
  getRequest,
  deleteRequest,
  formDataPostRequest,
  formDataPutRequest,
} from "../../../system/server-call";
import responseHandler from "../../../system/server-response-handler";

/**
 * The Machine Model Service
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
  return getRequest(`/api/v1/common/MachineModels${queryParam}`, true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// adding a new item in db
function addItem(data) {
  return formDataPostRequest("/api/v1/common/MachineModels", data).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// deleting the item
function deleteItem(id) {
  return deleteRequest(`/api/v1/common/MachineModels/${id}`, true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
function deleteMultiItems(data) {
  return postRequest("/api/v1/common/MachineModels/BulkDelete", data).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
// updating the item
function updateItem(id, data) {
  return formDataPutRequest(
    `/api/v1/common/MachineModels/${id}`,
    data,
    true
  ).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
function allMachineModels() {
  return getRequest("/api/v1/common/MachineModels/all", true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
function getAllPeripherals(id) {
  return getRequest(`/api/v1/common/MachineModelPeripherals/${id}`, true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
function getAllImages(id) {
  return getRequest(`/api/v1/common/machineModelImages/all/${id}`, true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
function deleteImage(id) {
  return deleteRequest(`/api/v1/common/machineModelImages/${id}`, true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
function getUniquePeripherals(id) {
  return getRequest(
    `/api/v1/common/MachineModelPeripherals/exclude/${id}`,
    true
  ).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
function addMachineModelPeripherals(data) {
  return postRequest("/api/v1/common/MachineModelPeripherals", data).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
function deleteMachineModelPeripherals(id) {
  return deleteRequest(
    `/api/v1/common/MachineModelPeripherals/${id}`,
    true
  ).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
function filterMachineModelPeripherals(id, filterExpression) {
  let queryParam = "?";

  if (filterExpression) {
    queryParam += `FilterExpression=${filterExpression}&`;
  }
  return getRequest(
    `/api/v1/common/MachineModelPeripherals/${id}${queryParam}`,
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

  return deleteRequest(`/api/v1/common/MachineModels${queryParam}`).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// exporting functions for other files
export const machineModelsService = {
  allItems,
  addItem,
  deleteItem,
  deleteMultiItems,
  updateItem,
  allMachineModels,
  getAllPeripherals,
  getAllImages,
  deleteImage,
  getUniquePeripherals,
  addMachineModelPeripherals,
  deleteMachineModelPeripherals,
  filterMachineModelPeripherals,
  deleteAllSelectedItems,
};
