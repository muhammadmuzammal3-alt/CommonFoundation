import { getRequest } from "../../../system/server-call";
import responseHandler from "../../../system/server-response-handler";

/**
 * The Organization Types Service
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
  return getRequest(`/api/v1/common/OrganizationTypes${queryParam}`, true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
function allOrganizationTypes() {
  return getRequest("/api/v1/common/OrganizationTypes/all", true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
// exporting functions for other files
export const organizationTypesService = {
  allItems,
  allOrganizationTypes,
};
