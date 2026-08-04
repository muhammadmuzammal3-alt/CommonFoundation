import { toast } from "react-toastify";
import {
  globalSystemConstants,
  dailyRequestedTransactionsConstants,
} from "../../Constants";
import { success, failure, custom } from "./utilities";
import { customToast } from "../../../../shared/utility";
import { GENERIC_CRUD } from "../../../../system/global-enums";
import { dailyRequestedTransactionsService } from "../../Services";

const {
  COMPONENT_NAME,
  DAILY_REQUESTED_TRANSACTIONS_ALL_LOCATION,
  DAILY_REQUESTED_TRANSACTIONS_ALL_SERVICE_POINT,
  DAILY_REQUESTED_TRANSACTIONS_ALL_ORDER_STATUS,
} = dailyRequestedTransactionsConstants;

const { RETRIEVE_All, EXPORT_ALL } = GENERIC_CRUD;

function resetAllExportItems() {
  return (dispatch) => {
    dispatch(failure(null, EXPORT_ALL, COMPONENT_NAME));
  };
}

function getAllItems(data) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + RETRIEVE_All,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    dailyRequestedTransactionsService
      .allItems(data)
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

function getAllItemsForExport(data) {
  return (dispatch) => {
    dispatch(custom(EXPORT_ALL, globalSystemConstants.SPINNER_ACTIVATE));
    dailyRequestedTransactionsService
      .allItems(data)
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

function getAllLocations() {
  return (dispatch) => {
    dailyRequestedTransactionsService.allLocations().then(
      (response) => {
        dispatch({ type: DAILY_REQUESTED_TRANSACTIONS_ALL_LOCATION, data: response });
      },
      (error) => {
        dispatch(failure(error, RETRIEVE_All + DAILY_REQUESTED_TRANSACTIONS_ALL_LOCATION));
        customToast(error, toast.TYPE.ERROR);
      }
    );
  };
}

function getAllServicePoints() {
  return (dispatch) => {
    dailyRequestedTransactionsService.allServicePoints().then(
      (response) => {
        dispatch({ type: DAILY_REQUESTED_TRANSACTIONS_ALL_SERVICE_POINT, data: response });
      },
      (error) => {
        dispatch(failure(error, RETRIEVE_All + DAILY_REQUESTED_TRANSACTIONS_ALL_SERVICE_POINT));
        customToast(error, toast.TYPE.ERROR);
      }
    );
  };
}

function getAllOrderStatus() {
  return (dispatch) => {
    dailyRequestedTransactionsService.allOrderStatus().then(
      (response) => {
        dispatch({ type: DAILY_REQUESTED_TRANSACTIONS_ALL_ORDER_STATUS, data: response });
      },
      (error) => {
        dispatch(failure(error, RETRIEVE_All + DAILY_REQUESTED_TRANSACTIONS_ALL_ORDER_STATUS));
        customToast(error, toast.TYPE.ERROR);
      }
    );
  };
}

export const dailyRequestedTransactionsActions = {
  getAllItems,
  resetAllExportItems,
  getAllItemsForExport,
  getAllLocations,
  getAllServicePoints,
  getAllOrderStatus,
};
