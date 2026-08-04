import { toast } from "react-toastify";
import i18next from "i18next";
import { systemActions } from "./index";
import { consolesService } from "../../Services";
import { GENERIC_CRUD } from "../../../../system";
import { request, success, failure, custom } from "./utilities";
import { customToast, customDeleteToast } from "../../../../shared";
import { globalSystemConstants, consolesConstants } from "../../Constants";

const {
  COMPONENT_NAME,
  ALL_CONSOLES,
  CONSOLES_MODAL_DATA,
  CONSOLES_LOCATIONS,
  CONSOLES_SERVICE_POINTS,
  CONSOLES_SERVICE_GROUPS,
  CONSOLES_GLOBAL_MESSAGES,
  CONSOLES_GLOBAL_CATEGORIES,
  CONSOLES_OPERATIONAL_STATUS,
  CONSOLES_GLOBAL_CATEGORIES_STATE,
} = consolesConstants;

const { CREATE, UPDATE, RETRIEVE_All, DELETE, EXPORT_ALL } = GENERIC_CRUD;

// get all item
function getAllItems(pageSize, pageIndex, sortBy, filterExpression) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + RETRIEVE_All,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    consolesService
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

// creating a new item
function addItem(data, gridState) {
  const { pageSize, index, sortBy, filterExpression } = gridState;
  return (dispatch) => {
    dispatch(request(data, CREATE, COMPONENT_NAME));
    dispatch(
      custom(
        COMPONENT_NAME + CREATE + UPDATE,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    consolesService
      .addItem(data)
      .then(
        (response) => {
          const message = i18next.t("console") + i18next.t("has_been_added");
          customToast(message, toast.TYPE.SUCCESS);
          dispatch(success(response, CREATE, COMPONENT_NAME));
          dispatch(getAllItems(pageSize, index, sortBy, filterExpression));
          dispatch(systemActions.isModalFormVisible(false));
        },
        (error) => {
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME + CREATE + UPDATE,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}

function deleteMultiItems(data, gridState) {
  const { pageSize, index, sortBy, filterExpression } = gridState;

  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + RETRIEVE_All,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    consolesService
      .deleteMultiItems(data)
      .then(
        (response) => {
          customDeleteToast(response, "console", "consoles");
          dispatch(getAllItems(pageSize, index, sortBy, filterExpression));
          dispatch(success(response, DELETE, COMPONENT_NAME));
          dispatch(systemActions.selectedRows([]));
        },
        (error) => {
          customToast(error, toast.TYPE.ERROR);
          dispatch(custom(error, DELETE, COMPONENT_NAME));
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

// update the item
function updateItem(id, data, gridState) {
  const { pageSize, index, sortBy, filterExpression } = gridState;

  return (dispatch) => {
    dispatch(request(id, UPDATE, COMPONENT_NAME));
    dispatch(
      custom(
        COMPONENT_NAME + CREATE + UPDATE,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    consolesService
      .updateItem(id, data)
      .then(
        (response) => {
          const message = i18next.t("console") + i18next.t("has_been_updated");
          customToast(message, toast.TYPE.SUCCESS);
          dispatch(getAllItems(pageSize, index, sortBy, filterExpression));
          dispatch(systemActions.isModalFormVisible(false));
          dispatch(success({ response, data, id }, UPDATE, COMPONENT_NAME));
        },
        (error) => {
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME + CREATE + UPDATE,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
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
    consolesService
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

// delete everything that is selected
function deleteAllSelectedItems(data, regrex) {
  const { pageSize, index, sortBy, filterExpression } = regrex;

  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + RETRIEVE_All,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    consolesService
      .deleteAllSelectedItems(data, filterExpression)
      .then(
        (response) => {
          const message = `${
            response.deleted + i18next.t("of") + response.total
          } ${
            response.total === 1 ? i18next.t("console") : i18next.t("consoles")
          }${i18next.t("has_been_deleted")}`;
          dispatch(getAllItems(pageSize, index, sortBy, filterExpression));
          customToast(message, toast.TYPE.SUCCESS);
          dispatch(success(response, DELETE, COMPONENT_NAME));
        },
        (error) => {
          customToast(error, toast.TYPE.ERROR);
          dispatch(custom(error, DELETE, COMPONENT_NAME));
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

function getConsoleDataById(id) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + RETRIEVE_All + CONSOLES_MODAL_DATA,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    consolesService
      .getConsoleDataById(id)
      .then(
        (response) => {
          dispatch(setConsolesLocations(response.location));
          dispatch(setConsolesServicePoints(response.servicePoints));
          dispatch(setConsolesServiceGroups(response.servicePointGroup));
          dispatch(setConsolesGlobalMessages(response.globalMessage));
          dispatch(setConsolesGlobalCategories(response.globalCategory));
          dispatch(setConsolesOperationalStatus(response.operationalStatus));
        },
        (error) => {
          dispatch(failure(error, RETRIEVE_All + ""));
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME + RETRIEVE_All + CONSOLES_MODAL_DATA,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}

function getAllConsoles() {
  return (dispatch) => {
    consolesService.allConsoles().then(
      (response) => {
        dispatch({ type: ALL_CONSOLES, data: response });
      },
      (error) => {
        dispatch(failure(error, RETRIEVE_All + ALL_CONSOLES));
        customToast(error, toast.TYPE.ERROR);
      }
    );
  };
}

function setConsolesLocations(data) {
  return (dispatch) => {
    dispatch(custom(data, CONSOLES_LOCATIONS));
  };
}

function setConsolesServicePoints(data) {
  return (dispatch) => {
    dispatch(custom(data, CONSOLES_SERVICE_POINTS));
  };
}

function setConsolesServiceGroups(data) {
  return (dispatch) => {
    dispatch(custom(data, CONSOLES_SERVICE_GROUPS));
  };
}

function setConsolesGlobalMessages(data) {
  return (dispatch) => {
    dispatch(custom(data, CONSOLES_GLOBAL_MESSAGES));
  };
}

function setConsolesGlobalCategories(data) {
  return (dispatch) => {
    dispatch(custom(data, CONSOLES_GLOBAL_CATEGORIES));
  };
}

function setConsolesOperationalStatus(data) {
  return (dispatch) => {
    dispatch(custom(data, CONSOLES_OPERATIONAL_STATUS));
  };
}

function getConsolesCategoriesTreeState() {
  return (dispatch) => {
    consolesService.getConsolesCategoriesTreeState().then(
      (response) => {
        dispatch(custom(response.items, CONSOLES_GLOBAL_CATEGORIES_STATE));
      },
      (error) => {
        dispatch(failure(error, CONSOLES_GLOBAL_CATEGORIES_STATE));
      }
    );
  };
}

function updateConsolesCategoriesTreeState(data) {
  return (dispatch) => {
    dispatch(custom(data, CONSOLES_GLOBAL_CATEGORIES_STATE));
  };
}

export const consolesActions = {
  addItem,
  updateItem,
  getAllItems,
  getAllConsoles,
  deleteMultiItems,
  resetAllExportItems,
  getAllItemsForExport,
  deleteAllSelectedItems,
  getConsoleDataById,
  setConsolesLocations,
  setConsolesServicePoints,
  setConsolesServiceGroups,
  setConsolesGlobalMessages,
  setConsolesGlobalCategories,
  setConsolesOperationalStatus,
  getConsolesCategoriesTreeState,
  updateConsolesCategoriesTreeState,
};
