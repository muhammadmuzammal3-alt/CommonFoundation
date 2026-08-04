import { toast } from "react-toastify";
import { request, success, failure, custom } from "./utilities";
import { customToast } from "../../../../shared";
import { GENERIC_CRUD } from "../../../../system";
import { userTypesService } from "../../Services";
import { globalSystemConstants, userTypesConstants } from "../../Constants";

const { COMPONENT_NAME, USER_TYPES_META_DATA } = userTypesConstants;
const { RETRIEVE_All, EXPORT_ALL } = GENERIC_CRUD;
// get all item
function getAllItems(pageSize, pageIndex, sortBy, filterExpression) {
  return (dispatch) => {
    dispatch(request("", RETRIEVE_All, COMPONENT_NAME));
    dispatch(
      custom(
        COMPONENT_NAME + RETRIEVE_All,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    userTypesService
      .allItems(pageSize, pageIndex, sortBy, filterExpression)
      .then(
        (response) => {
          dispatch(success(response, RETRIEVE_All, COMPONENT_NAME));
        },
        (error) => {
          dispatch(failure(error, RETRIEVE_All, COMPONENT_NAME));
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME + RETRIEVE_All,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}
function getAllUserTypes() {
  return (dispatch) => {
    userTypesService.allUserTypes().then(
      (response) => {
        dispatch({ type: USER_TYPES_META_DATA, data: response });
      },
      (error) => {
        dispatch(failure(error, RETRIEVE_All + USER_TYPES_META_DATA));
        customToast(error, toast.TYPE.ERROR);
      }
    );
  };
}
function resetAllExportItems() {
  return (dispatch) => {
    dispatch(failure(null, EXPORT_ALL, COMPONENT_NAME));
  };
}
function getAllItemsForExport(pageSize, pageIndex, sortBy, filterExpression) {
  return (dispatch) => {
    dispatch(custom(EXPORT_ALL, globalSystemConstants.SPINNER_ACTIVATE));
    userTypesService
      .allItems(pageSize, pageIndex, sortBy, filterExpression)
      .then(
        (response) => {
          dispatch(success(response, EXPORT_ALL, COMPONENT_NAME));
        },
        (error) => {
          dispatch(failure(error, EXPORT_ALL, COMPONENT_NAME));
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(custom(EXPORT_ALL, globalSystemConstants.SPINNER_DIACTIVATE));
      });
  };
}

export const userTypesActions = {
  getAllItems,
  getAllUserTypes,
  resetAllExportItems,
  getAllItemsForExport,
};
