import {
    postRequest,
    getRequest,
    deleteRequest,
    putRequest,
} from "../../../system/server-call";
import responseHandler from "../../../system/server-response-handler";

/**
 * The Services and Rules Service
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
    return getRequest(`/api/v1/tc/ServicesAndRules/${queryParam}`, true).then(
        (response) => responseHandler.handleServerResponse(response),
        (error) => responseHandler.handleHTTPResponses(error.response)
    );
}

// adding a new item in db
function addItem(data) {
    return postRequest("/api/v1/tc/ServicesAndRules", data).then(
        (response) => responseHandler.handleServerResponse(response),
        (error) => responseHandler.handleHTTPResponses(error.response)
    );
}

function deleteMultiItems(data) {
    return postRequest("/api/v1/tc/ServicesAndRules/BulkDelete", data).then(
        (response) => responseHandler.handleServerResponse(response),
        (error) => responseHandler.handleHTTPResponses(error.response)
    );
}
// updating the item
function updateItem(id, data) {
    return putRequest(`/api/v1/tc/ServicesAndRules/${id}`, data, true).then(
        (response) => responseHandler.handleServerResponse(response),
        (error) => responseHandler.handleHTTPResponses(error.response)
    );
}
// deleting all the item
function deleteAllSelectedItems(data, regrex) {
    const filterExpression = regrex || btoa("isActive==true");

    const queryParam = `?filterExpression=${filterExpression}`;

    return deleteRequest(`/api/v1/tc/ServicesAndRules${queryParam}`).then(
        (response) => responseHandler.handleServerResponse(response),
        (error) => responseHandler.handleHTTPResponses(error.response)
    );
}

function allServiceGroups() {
    return getRequest("/api/v1/common/ServicePointGroups/all", true).then(
        (response) => responseHandler.handleServerResponse(response),
        (error) => responseHandler.handleHTTPResponses(error.response)
    );
}

function getAssociatedRules(id) {
    return getRequest(`/api/v1/tc/ServicesAndRules/Rules/${id}`, true).then(
        (response) => responseHandler.handleServerResponse(response),
        (error) => responseHandler.handleHTTPResponses(error.response)
    );
}

function getAssociatedServicePointsGroups(id) {
    return getRequest(`/api/v1/tc/ServicesAndRules/ServicePointGroups/${id}`, true).then(
        (response) => responseHandler.handleServerResponse(response),
        (error) => responseHandler.handleHTTPResponses(error.response)
    );
}

function getAssociatedServicePoints(id) {
    return getRequest(`/api/v1/tc/ServicesAndRules/ServicePoints/${id}`, true).then(
        (response) => responseHandler.handleServerResponse(response),
        (error) => responseHandler.handleHTTPResponses(error.response)
    );
}

function allServicesRules() {
    return getRequest("/api/v1/tc/ServicesAndRules/all", true).then(
        (response) => responseHandler.handleServerResponse(response),
        (error) => responseHandler.handleHTTPResponses(error.response)
    );
}

function getAllWorkingSchedules() {
    return getRequest("/api/v1/common/WorkingSchedules/all", true).then(
        (response) => responseHandler.handleServerResponse(response),
        (error) => responseHandler.handleHTTPResponses(error.response)
    );
}

// exporting functions for other files
export const servicesAndRulesService = {
    allItems,
    addItem,
    deleteMultiItems,
    updateItem,
    deleteAllSelectedItems,
    allServiceGroups,
    allServicesRules,
    getAllWorkingSchedules,
    getAssociatedRules,
    getAssociatedServicePoints,
    getAssociatedServicePointsGroups,
};
