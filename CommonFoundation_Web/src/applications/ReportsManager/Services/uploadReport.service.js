import { saveAs } from "file-saver";
import {
  formDataPostRequest,
  formDataPutRequest,
  postRequest,
  getRequest,
  deleteRequest,
  getRequestReport,
} from "../../../system/server-call";
import responseHandler from "../../../system/server-response-handler";

/**
 * The Upload Report Service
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
  return getRequest(`/api/v1/reports/AdminReports${queryParam}`, true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// adding a new item in db
function addItem(data) {
  return formDataPostRequest("/api/v1/reports/AdminReports", data).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function deleteMultiItems(data) {
  return postRequest("/api/v1/reports/AdminReports/BulkDelete", data).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
// updating the item
function updateItem(id, data) {
  return formDataPutRequest(
    `/api/v1/reports/AdminReports/${id}`,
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

  return deleteRequest(`/api/v1/reports/AdminReports/${queryParam}`).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function getAllDataSource() {
  return getRequest("/api/v1/reports/AdminReports/allDataSources", true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function getAllReportsType() {
  return getRequest(
    "/api/v1/reports/adminReports/reportTypes",
    true
  ).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function getModalDataById(id) {
  return getRequest(`/api/v1/reports/AdminReports/${id}`, true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function exportDevExpressReport(id, fileName) {
  return getRequestReport(
    `/api/v1/reports/AdminReports/DownloadReport/${id}`,
    true
  ).then(
    (response) => {
      saveAs(response.data, `${fileName}.repx`);
    },
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// exporting functions for other files
export const uploadReportService = {
  allItems,
  addItem,
  deleteMultiItems,
  updateItem,
  deleteAllSelectedItems,
  getAllDataSource,
  getAllReportsType,
  getModalDataById,
  exportDevExpressReport,
};
