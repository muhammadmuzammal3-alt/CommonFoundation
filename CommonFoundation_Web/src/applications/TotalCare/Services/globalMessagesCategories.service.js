import {
  getRequest,
  postRequest,
  putRequest,
} from "../../../system/server-call";
import responseHandler from "../../../system/server-response-handler";

/**
 * The Global Messages Categories Service
 *
 * This is used for getting data from server and handling the business logic on that data
 */

// getting tree Data from server
function getTreeData() {
  return getRequest(`/api/v1/tc/GlobalCategory`, true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// Add new item in db
function addNode(data) {
  return postRequest("/api/v1/tc/GlobalCategory", data).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// Update item in db
function editNode(id, data) {
  return putRequest(`/api/v1/tc/GlobalCategory/${id}`, data).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function moveNode(id, data) {
  return putRequest(`/api/v1/tc/GlobalCategory/ChangeParent/${id}`, data).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// Delete item in db
function deleteNode(id, data) {
  return postRequest(`/api/v1/tc/GlobalCategory/delete/${id}`, data).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// Move tree node up
function moveTreeNodeUp(id, data) {
  return postRequest(`/api/v1/tc/GlobalCategory/MoveUp/${id}`, data).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
// Move tree node down
function moveTreeNodeDown(id, data) {
  return postRequest(`/api/v1/tc/GlobalCategory/MoveDown/${id}`, data).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function getAllGlobalCategories() {
  return getRequest("/api/v1/tc/GlobalCategory/active", true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// exporting functions for other files
export const globalMessagesCategoriesService = {
  getTreeData,
  addNode,
  editNode,
  moveNode,
  deleteNode,
  moveTreeNodeUp,
  moveTreeNodeDown,
  getAllGlobalCategories,
};
