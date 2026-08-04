/* eslint-disable import/no-cycle */
import { saveAs } from "file-saver";
import {
  getRequest,
  putRequest,
  postRequest,
  postRequestJsReports,
} from "../system/server-call";
import responseHandler from "../system/server-response-handler";
import { getDecryptPayload } from "../system"

/**
 * The Global Service
 *
 * This is used for getting data from server and handling the business logic on that data
 */
const payload = getDecryptPayload();

const USER_ID = (payload.user && payload.user.id) || 0;

// updating the item
function setPreferredLocale(id, data) {
  return putRequest(`/api/v1/user/Users/Preferences/${id}`, data, true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// getting all items from server
function allInactivationReasons() {
  return getRequest("/api/v1/common/InactivationReason/all", true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function getAllColumnPreferences(SCREEN_ID) {
  return getRequest(
    `/api/v1/user/ColPreferences/visible/${USER_ID}/${SCREEN_ID}`,
    true
  ).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function setColumnPreferences(data) {
  return postRequest(
    `/api/v1/user/ColPreferences/visible/${data.userId}`,
    data
  ).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function setColumnOrder(data) {
  return postRequest(
    `/api/v1/user/ColPreferences/order/${data.userId}`,
    data
  ).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function setExportAudit(data) {
  return postRequest("/api/v1/audit/export/", data).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function pdfExportJsReport(data, fileName) {
  return postRequestJsReports(data).then(
    (response) => {
      saveAs(response.data, `${fileName}.pdf`);
    },
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// getting all items from server
function allAuditItems(pageSize, pageIndex, sortBy, filterExpression) {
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
  if (filterExpression) {
    queryParam += `FilterExpression=${filterExpression}&`;
  }
  return getRequest(`/api/v1/audit${queryParam}`, true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function getAllReports() {
  let payload = getDecryptPayload();
  let id = (payload.user && payload.user.id) || 0;
  return getRequest(
    `/api/v1/user/userReports/${id}`,
    true
  ).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// exporting functions for other files
export const globalService = {
  
  setExportAudit,
  allInactivationReasons,
  getAllColumnPreferences,
  setColumnPreferences,
  pdfExportJsReport,
  allAuditItems,
  setPreferredLocale,
  setColumnOrder,
  getAllReports,
};
