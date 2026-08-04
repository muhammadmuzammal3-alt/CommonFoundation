import { getRequest, postRequest } from "../../../system/server-call";
import responseHandler from "../../../system/server-response-handler";

/**
 * The Service Point Availability Service
 *
 * This is used for getting data from server and handling the business logic on that data
 */

// getting all items from server

function allItems(data) {
  return postRequest("/api/v1/tc/ServicePointAvailability", data).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function getAllOrganizations(data) {
  return getRequest("/api/v1/common/Organizations/all", data).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function getAllServicePoints(data) {
  return getRequest("/api/v1/common/ServicePoints/all", data).then(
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

// exporting functions for other files
export const servicePointAvailabilityService = {
  allItems,
  getAllServices,
  getAllOrganizations,
  getAllServicePoints,
  getAllServiceGroups,
};
