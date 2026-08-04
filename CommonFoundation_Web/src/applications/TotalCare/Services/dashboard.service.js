import {
  getRequest,
  putRequest,
  postRequest,
} from "../../../system/server-call";
import responseHandler from "../../../system/server-response-handler";

/**
 * The Dashboard Service
 *
 * This is used for getting data from server and handling the business logic on that data
 */
function getAllConsolesData() {
  return getRequest(`/api/v1/tc/dashboard`, true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function getRefreshConsoleData(id) {
  return getRequest(`/api/v1/tc/dashboard/console/${id}`, true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function updateConsoleViewTypePreference(consoleId, viewTypeId) {
  return putRequest(
    `/api/v1/tc/dashboard/Preference/${consoleId}/${viewTypeId}`,
    true
  ).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function updateConsoleOrderPreference(data) {
  return postRequest(`/api/v1/tc/dashboard/order`, data, true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// exporting functions for other files
export const dashboardService = {
  getAllConsolesData,
  getRefreshConsoleData,
  updateConsoleViewTypePreference,
  updateConsoleOrderPreference,
};
