/* eslint-disable import/no-cycle */
import { loginConstants } from "../constants";
import { getRequest } from "../system/server-call";
import responseHandler from "../system/server-response-handler";
import { setItemToStorage, getItemFromStorage } from "../system";
/**
 * The User Preferences Service
 *
 * This is used for getting data from server and handling the business logic on that data
 */

// handling the User Detail response, the data store in the local storage
function handleUserDetailResponse(response) {
  const { status } = response.data;
  const locale = getItemFromStorage("locale");

  if (status !== loginConstants.LOGIN_STATUS.SUCCESS) {
    return responseHandler.handleServerResponse(response);
  }

  setItemToStorage("dateFormat", response.data.payload.items.dateFormat.format);
  setItemToStorage(
    "locale",
    locale ? locale : response.data.payload.items.preferences.locale
  );
  setItemToStorage(
    "pageSize",
    response.data.payload.items.preferences.pageSize ||
      process.env.REACT_APP_PAGE_SIZE
  );
  setItemToStorage(
    "thousandSeparator",
    response.data.payload.items.thousandSeparator.separator
  );
  setItemToStorage(
    "decimalSeparator",
    response.data.payload.items.decimalSeparator.separator
  );

  return response.data.payload;
}

// getting all items from server
function getUserDetails() {
  return getRequest("/api/v1/user/UserDetail", true).then(
    (response) => handleUserDetailResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// getting all items from server
function getTranslations() {
  return getRequest("/api/v1/user/UserDetail/translations", false).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// exporting functions for other files
export const userPreferencesService = {
  getUserDetails,
  getTranslations,
};
