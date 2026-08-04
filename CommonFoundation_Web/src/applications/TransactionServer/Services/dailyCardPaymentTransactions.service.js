import { postRequest, getRequest } from "../../../system/server-call";
import responseHandler from "../../../system/server-response-handler";

/**
 * The Daily Card Payment Transactions Service
 *
 * This is used for getting data from server and handling the business logic on that data
 */

// getting all items from server

function allItems(data) {
  return postRequest("/api/v1/cts/CardPaymentTransactionsReport", data).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function allLocations() {
  return getRequest("/api/v1/cts/TransactionsReport/LocationCodes", true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function allServicePoints() {
  return getRequest("/api/v1/cts/TransactionsReport/SpCodes", true).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function allCards() {
  return getRequest(
    "/api/v1/cts/CardPaymentTransactionsReport/Cards",
    true
  ).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// exporting functions for other files
export const dailyCardPaymentTransactionsService = {
  allItems,
  allLocations,
  allServicePoints,
  allCards,
};
