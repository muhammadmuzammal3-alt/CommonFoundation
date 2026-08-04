import {
  postRequest,
  getRequest,
  deleteRequest,
  putRequest,
} from "../../../system/server-call";
import responseHandler from "../../../system/server-response-handler";

/**
 * The Downtime Messages Lists Service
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
  return getRequest(
    `/api/v1/tc/DowntimeMessageCategory/${queryParam}`,
    true
  ).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// adding a new item in db
function addListSetupItem(data) {
  return postRequest("/api/v1/tc/DowntimeMessageCategory/ListSetup", data).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function deleteMultiItems(data) {
  return postRequest(
    "/api/v1/tc/DowntimeMessageCategory/DowntimeCategoryList/BulkDelete",
    data
  ).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
// updating the item
function updateListSetupItem(id, data) {
  return putRequest(
    `/api/v1/tc/DowntimeMessageCategory/ListSetup/${id}`,
    data,
    true
  ).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
// deleting all the item
function deleteAllSelectedItems(data, regrex) {
  const filterExpression = regrex || btoa("isActive==true");

  const queryParam = `?filterExpression=${filterExpression}`;

  return deleteRequest(
    `/api/v1/tc/DowntimeMessageCategory/DowntimeCategoryList/DeleteAll${queryParam}`
  ).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function getAllOrganizations() {
  return getRequest("/api/v1/common/Organizations/all", true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function getAllGlobalMessages() {
  return getRequest(
    `/api/v1/tc/DowntimeMessageCategory/MessageSetup/GlobalMessages`,
    true
  ).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function getAllDowntimeMessagesList() {
  return getRequest(
    "/api/v1/tc/DowntimeMessageCategory/MessageCategory/ShortDescriptions",
    true
  ).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function getTreeData(id) {
  return getRequest(
    `/api/v1/tc/DowntimeMessageCategory/CategorySetupTree/${id}`,
    true
  ).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function getTableTreeData(id) {
  return getRequest(
    `/api/v1/tc/DowntimeMessageCategory/CategoryTreeWithMessages/${id}`,
    true
  ).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// Add new item in db
function addNode(data) {
  return postRequest(
    "/api/v1/tc/DowntimeMessageCategory/CategorySetup",
    data
  ).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
// Update item in db
function editNode(id, data) {
  return putRequest(
    `/api/v1/tc/DowntimeMessageCategory/CategorySetup/${id}`,
    data
  ).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
function moveNode(id, data) {
  return putRequest(
    `/api/v1/tc/DowntimeMessageCategory/CategorySetup/ChangeParent/${id}`,
    data
  ).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
// Delete item in db
function deleteNode(id, data) {
  return postRequest(
    `/api/v1/tc/DowntimeMessageCategory/CategorySetup/delete/${id}`,
    data
  ).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// Move tree node up
function moveTreeNodeUp(id, data) {
  return postRequest(
    `/api/v1/tc/DowntimeMessageCategory/CategorySetup/MoveUp/${id}`,
    data
  ).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
// Move tree node down
function moveTreeNodeDown(id, data) {
  return postRequest(
    `/api/v1/tc/DowntimeMessageCategory/CategorySetup/MoveDown/${id}`,
    data
  ).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// add message
function addGlobalMessage(data) {
  return postRequest(
    "/api/v1/tc/DowntimeMessageCategory/MessageSetup",
    data
  ).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// deleting the message
function deleteGlobalMessage(id) {
  return deleteRequest(
    `/api/v1/tc/DowntimeMessageCategory/MessageSetup/${id}`,
    true
  ).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// Update item in db
function changeCategory(data) {
  return putRequest(
    `/api/v1/tc/DowntimeMessageCategory/MessageSetupUpdate`,
    data
  ).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// duplicating the item
function dupicateDowntimeMessageList(id, data) {
  return postRequest(
    `/api/v1/tc/DowntimeMessageCategory/DuplicateListCategorySetup/${id}`,
    data
  ).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// exporting functions for other files
export const downtimeMessagesListsService = {
  allItems,
  deleteMultiItems,
  deleteAllSelectedItems,

  addListSetupItem,
  updateListSetupItem,
  dupicateDowntimeMessageList,
  getAllOrganizations,
  getAllGlobalMessages,
  getAllDowntimeMessagesList,

  getTreeData,
  addNode,
  editNode,
  moveNode,
  deleteNode,
  moveTreeNodeUp,
  moveTreeNodeDown,
  getTableTreeData,
  addGlobalMessage,
  deleteGlobalMessage,
  changeCategory,
};
