import { toast } from "react-toastify";
import {
  globalSystemConstants,
  dailyCardPaymentTransactionsConstants,
} from "../../Constants";
import { success, failure, custom } from "./utilities";
import { customToast } from "../../../../shared/utility";
import { GENERIC_CRUD } from "../../../../system/global-enums";
import { dailyCardPaymentTransactionsService } from "../../Services";

const {
  COMPONENT_NAME,
  DAILY_CARD_PAYMENT_TRANSACTIONS_ALL_CARD,
  DAILY_CARD_PAYMENT_TRANSACTIONS_ALL_LOCATION,
  DAILY_CARD_PAYMENT_TRANSACTIONS_ALL_SERVICE_POINT,
} = dailyCardPaymentTransactionsConstants;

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
    dailyCardPaymentTransactionsService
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
    dailyCardPaymentTransactionsService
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
    dailyCardPaymentTransactionsService.allLocations().then(
      (response) => {
        dispatch({ type: DAILY_CARD_PAYMENT_TRANSACTIONS_ALL_LOCATION, data: response });
      },
      (error) => {
        dispatch(failure(error, RETRIEVE_All + DAILY_CARD_PAYMENT_TRANSACTIONS_ALL_LOCATION));
        customToast(error, toast.TYPE.ERROR);
      }
    );
  };
}

function getAllServicePoints() {
  return (dispatch) => {
    dailyCardPaymentTransactionsService.allServicePoints().then(
      (response) => {
        dispatch({ type: DAILY_CARD_PAYMENT_TRANSACTIONS_ALL_SERVICE_POINT, data: response });
      },
      (error) => {
        dispatch(failure(error, RETRIEVE_All + DAILY_CARD_PAYMENT_TRANSACTIONS_ALL_SERVICE_POINT));
        customToast(error, toast.TYPE.ERROR);
      }
    );
  };
}

function getAllCards() {
  return (dispatch) => {
    dailyCardPaymentTransactionsService.allCards().then(
      (response) => {
        dispatch({ type: DAILY_CARD_PAYMENT_TRANSACTIONS_ALL_CARD, data: response });
      },
      (error) => {
        dispatch(failure(error, RETRIEVE_All + DAILY_CARD_PAYMENT_TRANSACTIONS_ALL_CARD));
        customToast(error, toast.TYPE.ERROR);
      }
    );
  };
}

export const dailyCardPaymentTransactionsActions = {
  getAllItems,
  resetAllExportItems,
  getAllItemsForExport,
  getAllLocations,
  getAllServicePoints,
  getAllCards,
};
