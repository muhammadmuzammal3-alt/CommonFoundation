import { deleteRequest, putRequest } from "../system/server-call";
// eslint-disable-next-line import/no-cycle
import responseHandler from "../system/server-response-handler";

function removeScreenFromFavouritesList(USER_ID, SCREEN_ID) {
  return deleteRequest(
    `/api/v1/user/ScreenPreferences/${USER_ID}/${SCREEN_ID}`,
    true
  ).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

function saveScreenInFavouritesList(USER_ID, SCREEN_ID) {
  return putRequest(
    `/api/v1/user/ScreenPreferences/${USER_ID}/${SCREEN_ID}`,
    true
  ).then(
    (response) => responseHandler.handleServerResponse(response),
    (error) => responseHandler.handleHTTPResponses(error.response)
  );
}

// exporting functions for other files
export const containerService = {
  saveScreenInFavouritesList,
  removeScreenFromFavouritesList,
};
