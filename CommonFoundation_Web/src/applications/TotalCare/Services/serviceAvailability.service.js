import { getRequest, postRequest } from "../../../system/server-call";
import responseHandler from "../../../system/server-response-handler";

/**
 * The Service Availability Service
 *
 * This is used for getting data from server and handling the business logic on that data
 */

// getting all items from server

function allItems(data) {
  return postRequest("/api/v1/tc/ServiceAvailability", data).then(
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

function getAllServicePoints() {
  return getRequest("/api/v1/common/ServicePoints/all", true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function getAllServiceGroups() {
  return getRequest("/api/v1/common/ServicePointGroups/all", true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function getAllServices() {
  return getRequest("/api/v1/tc/ServicesAndRules/allServices", true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function getServiceUptimePerDay(data, id) {
  return postRequest(
    `/api/v1/tc/ServiceAvailability/ServiceUptimePerDay/${id}`,
    data
  ).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function getServicePointServiceUptimePerDay(data, id) {
  return postRequest(
    `/api/v1/tc/ServiceAvailability/ServicePointServiceUptimePerDay/${id}`,
    data
  ).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// exporting functions for other files
export const serviceAvailabilityService = {
  allItems,
  getAllServices,
  getAllOrganizations,
  getAllServicePoints,
  getAllServiceGroups,
  getServiceUptimePerDay,
  getServicePointServiceUptimePerDay,
};
