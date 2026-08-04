import { postRequest, putRequest } from "../../../system/server-call";
import responseHandler from "../../../system/server-response-handler";

/**
 * The Suspect Transaction Service
 *
 * This is used for getting data from server and handling the business logic on that data
 */

// getting all items from server

function allItems(data) {
  return postRequest("/api/v1/cts/Transactions", data).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function repostTransactions(data) {
  return putRequest("/api/v1/cts/Transactions/RePost", data).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function closeTransactionsManually(data) {
  return putRequest("/api/v1/cts/Transactions/ManuallyClose", data).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// exporting functions for other files
export const suspectTransactionService = {
  allItems,
  repostTransactions,
  closeTransactionsManually,
};
