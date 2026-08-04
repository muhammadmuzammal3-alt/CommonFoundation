import { getRequest, putRequest } from "../../../system/server-call";
import responseHandler from "../../../system/server-response-handler";

/**
 * The Translation Service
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
  return getRequest(`/api/v1/common/Localization${queryParam}`, true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// updating the item
function updateItem(id, data) {
  return putRequest(`/api/v1/common/Localization/${id}`, data, true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function getAllTranslation() {
  return getRequest("/api/v1/common/Localization/all", true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function getAllScreens() {
  return getRequest("/api/v1/user/Screens/all", true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// exporting functions for other files
export const translationService = {
  allItems,
  updateItem,
  getAllScreens,
  getAllTranslation,
};
