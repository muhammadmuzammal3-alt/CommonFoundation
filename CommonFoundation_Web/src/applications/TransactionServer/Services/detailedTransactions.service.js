import { postRequest, getRequest } from "../../../system/server-call";
import responseHandler from "../../../system/server-response-handler";

/**
 * The Detailed Transactions Service
 *
 * This is used for getting data from server and handling the business logic on that data
 */

// getting all items from server

function allBranches() {
    return getRequest("/api/v1/cts/Branches", true).then(
        (response) => responseHandler.handleServerResponse(response),
        (error) => responseHandler.handleHTTPResponses(error.response)
    );
}

function allProducts() {
    return getRequest("/api/v1/cts/Products", true).then(
        (response) => responseHandler.handleServerResponse(response),
        (error) => responseHandler.handleHTTPResponses(error.response)
    );
}


function allItems(data) {
    return postRequest("/api/v1/cts/TransactionDetails", data).then(
        (response) => responseHandler.handleServerResponse(response),
        (error) => responseHandler.handleHTTPResponses(error.response)
    );
}

// exporting functions for other files
export const detailedTransactionsService = {
    allItems,
    allBranches,
    allProducts,
};
