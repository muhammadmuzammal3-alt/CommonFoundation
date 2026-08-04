import { getRequest } from "../../../system/server-call";
import responseHandler from "../../../system/server-response-handler";

/**
 * The Total care GlobalService
 *
 * This is used for getting data from server and handling the business logic on that data
 */

function allHolidayProfiles() {
  return getRequest("/api/v1/tc/HolidayProfiles/all", true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
function getAllLocations() {
  return getRequest("/api/v1/tc/CommonLocations/all", true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
function getAllMachines() {
  return getRequest("/api/v1/tc/machines/all", true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
function allServiceGroups() {
  return getRequest("/api/v1/tc/ServicePointGroups/all", true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}
function allWorkingSchedules() {
  return getRequest("/api/v1/tc/WorkingSchedules/all", true).then(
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

function getAllUsers() {
  return getRequest("/api/v1/user/users/all", true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function getAllUserGroups() {
  return getRequest("/api/v1/user/usergroups/all", true).then(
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

function getAllRoles() {
  return getRequest("/api/v1/user/Roles/all", true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// exporting functions for other files
export const tcGlobalService = {
  getAllLocations,
  getAllMachines,
  allHolidayProfiles,
  allServiceGroups,
  allWorkingSchedules,
  getAllOrganizations,
  getAllUsers,
  getAllRoles,
  getAllUserGroups,
  getAllContactTypes,
};
