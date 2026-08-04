import {
  postRequest,
  getRequest,
  deleteRequest,
  putRequest,
} from "../../../system/server-call";
import responseHandler from "../../../system/server-response-handler";

/**
 * The Contacts Service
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
  return getRequest(`/api/v1/common/Contacts${queryParam}`, true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// adding a new item in db
function addItem(data) {
  return postRequest("/api/v1/common/Contacts", data).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// updating the item
function updateItem(id, data) {
  return putRequest(`/api/v1/common/Contacts/${id}`, data, true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function multipleUpdateItem(userData) {
  return putRequest("/api/v1/common/Contacts/BulkUpdate", userData).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// deleting the item
function deleteItem(id) {
  return deleteRequest(`/api/v1/common/Contacts/${id}`, true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function deleteMultiItems(data) {
  return postRequest("/api/v1/common/Contacts/BulkDelete", data).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// deleting all items
function deleteAllSelectedItems(data, regrex) {
  const filterExpression = regrex || btoa("isActive==true");

  const queryParam = `?filterExpression=${filterExpression}`;

  return deleteRequest(`/api/v1/common/Contacts${queryParam}`).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function getAssociatedLocations(id) {
  return getRequest(`/api/v1/common/Contacts/Locations/${id}`, true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function getAssociatedServicePoints(id) {
  return getRequest(`/api/v1/common/Contacts/ServicePoints/${id}`, true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function getAssociatedServicePointGroups(id) {
  return getRequest(
    `/api/v1/common/Contacts/ServicePointGroups/${id}`,
    true
  ).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function getAllContacts() {
  return getRequest("/api/v1/common/Contacts/all", true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function getAllContactTypes() {
  return getRequest("/api/v1/common/Contacts/allContactTypes", true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function deleteContact(data) {
  return postRequest("/api/v1/common/Contacts/HardDeleteById", data).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// exporting functions for other files
export const contactsService = {
  allItems,
  addItem,
  updateItem,
  deleteItem,
  deleteMultiItems,
  multipleUpdateItem,
  deleteAllSelectedItems,
  getAllContacts,
  getAllContactTypes,
  getAssociatedLocations,
  getAssociatedServicePoints,
  getAssociatedServicePointGroups,
  deleteContact,
};
