import {
  formDataPostRequest,
  formDataPutRequest,
  postRequest,
  putRequest,
  getRequest,
  deleteRequest,
} from "../../../system/server-call";
import responseHandler from "../../../system/server-response-handler";

/**
 * The Organization Service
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
  return getRequest(`/api/v1/common/Organizations${queryParam}`, true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// adding a new item in db
function addItem(data) {
  return formDataPostRequest("/api/v1/common/Organizations", data).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// deleting the item
function deleteItem(id) {
  return deleteRequest(`/api/v1/common/Organizations/${id}`, true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function deleteMultiItems(data) {
  return postRequest("/api/v1/common/Organizations/BulkDelete", data).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// updating the item
function updateItem(id, data) {
  return formDataPutRequest(
    `/api/v1/common/Organizations/${id}`,
    data,
    true
  ).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function allOrganizations() {
  return getRequest("/api/v1/common/Organizations/all", true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// deleting the item
function deleteAllSelectedItems(data, regrex) {
  const filterExpression = regrex || btoa("isActive==true");
  const queryParam = `?filterExpression=${filterExpression}`;
  return deleteRequest(`/api/v1/common/Organizations${queryParam}`).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function getAllDateFormats() {
  return getRequest("/api/v1/common/Organizations/allDateFormates", true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function getAllThousandSeparator() {
  return getRequest(
    "/api/v1/common/Organizations/ThousandSeparators",
    true
  ).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function getAssociatedContact(id) {
  return getRequest(`/api/v1/common/Organizations/Contacts/${id}`, true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// adding a item
function addCommunictionChannelEmail(data) {
  return postRequest("/api/v1/common/Organizations/EmailAlert", data).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// updating the item
function updateCommunictionChannelEmail(id, data) {
  return putRequest(
    `/api/v1/common/Organizations/EmailAlert/${id}`,
    data,
    true
  ).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// adding a item
function addCommunictionChannelSms(data) {
  return postRequest("/api/v1/common/Organizations/SMSAlert", data).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// updating the item
function updateCommunictionChannelSms(id, data) {
  return putRequest(
    `/api/v1/common/Organizations/SMSAlert/${id}`,
    data,
    true
  ).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// adding a item
function addCommunictionChannelViber(data) {
  return postRequest("/api/v1/common/Organizations/ViberAlert", data).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// updating the item
function updateCommunictionChannelViber(id, data) {
  return putRequest(
    `/api/v1/common/Organizations/ViberAlert/${id}`,
    data,
    true
  ).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// exporting functions for other files
export const organizationService = {
  allItems,
  addItem,
  updateItem,
  deleteItem,
  deleteMultiItems,
  deleteAllSelectedItems,
  allOrganizations,
  getAllDateFormats,
  getAssociatedContact,
  getAllThousandSeparator,

  addCommunictionChannelSms,
  addCommunictionChannelEmail,
  addCommunictionChannelViber,
  updateCommunictionChannelSms,
  updateCommunictionChannelEmail,
  updateCommunictionChannelViber,
};
