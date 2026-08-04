import { toast } from "react-toastify";
import i18next from "i18next";
import { success, failure, custom } from "./utilities";
import { customToast } from "../../../../shared";
import { GENERIC_CRUD } from "../../../../system";
import { suspectTransactionService } from "../../Services";
import {
  globalSystemConstants,
  suspectTransactionConstants,
} from "../../Constants";

const { COMPONENT_NAME, FILTER_ACTIONS } = suspectTransactionConstants;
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
    suspectTransactionService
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
    suspectTransactionService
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

function repostTransactions(data, allRowsCheckBoxToggler, defaultParameters) {
  return (dispatch) => {
    suspectTransactionService.repostTransactions(data).then(
      (response) => {
        dispatch(getAllItems(defaultParameters));
        allRowsCheckBoxToggler(false);
        const message = i18next.t("repost_successfully");
        customToast(message, toast.TYPE.SUCCESS);
      },
      (error) => {
        customToast(error, toast.TYPE.ERROR);
      }
    );
  };
}

function closeTransactionsManually(
  data,
  allRowsCheckBoxToggler,
  defaultParameters
) {
  return (dispatch) => {
    suspectTransactionService.closeTransactionsManually(data).then(
      (response) => {
        dispatch(getAllItems(defaultParameters));
        allRowsCheckBoxToggler(false);
        const message = i18next.t("manually_closed_successfully");
        customToast(message, toast.TYPE.SUCCESS);
      },
      (error) => {
        customToast(error, toast.TYPE.ERROR);
      }
    );
  };
}

function isFilterActionsDisable(data) {
  return (dispatch) => {
    dispatch(custom(data, FILTER_ACTIONS));
  };
}

export const suspectTransactionActions = {
  getAllItems,
  resetAllExportItems,
  getAllItemsForExport,
  repostTransactions,
  closeTransactionsManually,
  isFilterActionsDisable,
};
