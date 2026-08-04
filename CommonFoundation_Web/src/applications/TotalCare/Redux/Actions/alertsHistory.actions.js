import { toast } from "react-toastify";
import { customToast } from "../../../../shared";
import { GENERIC_CRUD } from "../../../../system";
import { alertsHistoryService } from "../../Services";
import { request, success, failure, custom } from "./utilities";
import { globalSystemConstants, alertsHistoryConstants } from "../../Constants";

const { COMPONENT_NAME, ALL_STATUS } = alertsHistoryConstants;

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
    alertsHistoryService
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

// get all items
function getAllItemsForExport(pageSize, pageIndex, sortBy, filterExpression) {
  return (dispatch) => {
    dispatch(custom(EXPORT_ALL, globalSystemConstants.SPINNER_ACTIVATE));
    alertsHistoryService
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

function resetAllExportItems() {
  return (dispatch) => {
    dispatch(failure(null, EXPORT_ALL, COMPONENT_NAME));
  };
}

function getAllStatus() {
  return (dispatch) => {
    alertsHistoryService.getAllStatus().then(
      (response) => {
        // update allMachine state in machine reducer of common foundation
        dispatch({ type: ALL_STATUS, data: response });
      },
      (error) => {
        dispatch(failure(error, RETRIEVE_All + ALL_STATUS));
        customToast(error, toast.TYPE.ERROR);
      }
    );
  };
}

export const alertsHistoryActions = {
  getAllItems,
  getAllStatus,
  resetAllExportItems,
  getAllItemsForExport,
};
