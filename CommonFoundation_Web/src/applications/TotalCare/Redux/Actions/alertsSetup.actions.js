import i18next from "i18next";
import { toast } from "react-toastify";
import { globalSystemConstants, alertsSetupConstants } from "../../Constants";
import { systemActions } from "./index";
import { GENERIC_CRUD } from "../../../../system";
import { request, success, failure, custom } from "./utilities";
import { alertsSetupService, alertTemplatesService } from "../../Services";
import { customToast, customDeleteToast } from "../../../../shared";

const {
  COMPONENT_NAME,
  ALERTS_SETUP_ID,
  ADD_ALERT_TEMPLATE,
  ALERT_MODAL_DATA,
  REMINDER_MODAL_DATA,
  UPDATE_REMINDER_TABLE,
  FORM_STATE_OF_ALERTS_SETUP,
  ALL_TEMPLATES_BY_ORGANIZATION,
  ALL_GLOBAL_MESSAGE_WITH_OUT_INFO,
} = alertsSetupConstants;

const { CREATE, UPDATE, RETRIEVE_All, DELETE, EXPORT_ALL } = GENERIC_CRUD;

// get all item
function getAllItems(pageSize, pageIndex, sortBy, filterExpression, data) {
  return (dispatch) => {
    dispatch(request("", RETRIEVE_All, COMPONENT_NAME));
    dispatch(
      custom(
        COMPONENT_NAME + RETRIEVE_All,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    alertsSetupService
      .allItems(pageSize, pageIndex, sortBy, filterExpression, data)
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
    alertsSetupService
      .addItem(data)
      .then(
        (response) => {
          if (response.id && response.id !== null) {
            dispatch(setAlertsSetupId(response.id));
          }
          const message =
            i18next.t("alerts_setup") + i18next.t("has_been_added");
          customToast(message, toast.TYPE.SUCCESS);
          dispatch(success(response, CREATE, COMPONENT_NAME));
          dispatch(systemActions.isModalFormVisible(false));
          dispatch(getAllItems(pageSize, index, sortBy, filterExpression));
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
// delete item
function deleteItem(id) {
  return (dispatch) => {
    dispatch(request(id, DELETE, COMPONENT_NAME));
    dispatch(
      custom(
        COMPONENT_NAME + RETRIEVE_All,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    alertsSetupService
      .deleteItem(id)
      .then(
        (response) => {
          const message =
            i18next.t("alerts_setup") + i18next.t("has_been_deleted");
          customToast(message, toast.TYPE.SUCCESS);
          dispatch(success({ response, id }, DELETE, COMPONENT_NAME));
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
function deleteMultiItems(data, gridState) {
  const { pageSize, sortBy, index, filterExpression } = gridState;
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + RETRIEVE_All,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    alertsSetupService
      .deleteMultiItems(data)
      .then(
        (response) => {
          customDeleteToast(response, "alerts_setup", "alerts_setup");
          dispatch(success(response, DELETE, COMPONENT_NAME));
          dispatch(getAllItems(pageSize, index, sortBy, filterExpression));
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
    alertsSetupService
      .updateItem(id, data)
      .then(
        (response) => {
          if (response.id && response.id !== null) {
            dispatch(setAlertsSetupId(response.id));
          }
          const message =
            i18next.t("alerts_setup") + i18next.t("has_been_updated");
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
// get all items
function getAllItemsForExport(pageSize, pageIndex, sortBy, filterExpression) {
  return (dispatch) => {
    dispatch(custom(EXPORT_ALL, globalSystemConstants.SPINNER_ACTIVATE));
    alertsSetupService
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
// delete everything that is selected
function deleteAllSelectedItems(data, regrex) {
  const { pageSize, index, sortBy, filterExpression, filterData } = regrex;

  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + RETRIEVE_All,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    alertsSetupService
      .deleteAllSelectedItems(data, filterExpression, filterData)
      .then(
        (response) => {
          const message = `${
            response.deleted + i18next.t("of") + response.total
          } ${
            response.total === 1
              ? i18next.t("alerts_setup")
              : i18next.t("alerts_setup")
          }${i18next.t("has_been_deleted")}`;
          dispatch(
            getAllItems(pageSize, index, sortBy, filterExpression, filterData)
          );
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

function setFormState(data) {
  return (dispatch) => {
    dispatch(custom(data, FORM_STATE_OF_ALERTS_SETUP));
  };
}

// creating a new item
function addAlertTemplateItem(data) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + ADD_ALERT_TEMPLATE,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    alertTemplatesService
      .addItem(data)
      .then(
        (response) => {
          const message =
            i18next.t("alert_templates") + i18next.t("has_been_added");
          customToast(message, toast.TYPE.SUCCESS);
          dispatch(systemActions.isModalViewFormClose(false));
        },
        (error) => {
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME + ADD_ALERT_TEMPLATE,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}

function getAllTemplatesByOragnization(data) {
  return (dispatch) => {
    alertsSetupService.getAllTemplatesByOragnization(data).then(
      (response) => {
        dispatch({ type: ALL_TEMPLATES_BY_ORGANIZATION, data: response });
      },
      (error) => {
        dispatch(failure(error, RETRIEVE_All + ALL_TEMPLATES_BY_ORGANIZATION));
        customToast(error, toast.TYPE.ERROR);
      }
    );
  };
}

function getAlertModalDataById(id) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + RETRIEVE_All,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    alertsSetupService
      .getAlertModalDataById(id)
      .then(
        (response) => {
          dispatch({
            type: ALERT_MODAL_DATA,
            data: response,
          });
        },
        (error) => {
          dispatch(failure(error, RETRIEVE_All + ALERT_MODAL_DATA));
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

function setAlertModalData(data) {
  return (dispatch) => {
    dispatch(custom(data, ALERT_MODAL_DATA));
  };
}

// get Reminder Modal Data
function getReminderModalDataById(id) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + RETRIEVE_All,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    alertsSetupService
      .getReminderModalDataById(id)
      .then(
        (response) => {
          dispatch({
            type: REMINDER_MODAL_DATA,
            data: response,
          });
        },
        (error) => {
          dispatch(failure(error, RETRIEVE_All + REMINDER_MODAL_DATA));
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

function setReminderModalData(data) {
  return (dispatch) => {
    dispatch(custom(data, REMINDER_MODAL_DATA));
  };
}
//
function setAlertsSetupId(id) {
  return (dispatch) => {
    dispatch(custom(id, ALERTS_SETUP_ID));
  };
}

// creating a new reminder item
function addReminder(data) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + CREATE + UPDATE,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    alertsSetupService
      .addReminder(data)
      .then(
        (response) => {
          dispatch({
            type: UPDATE_REMINDER_TABLE,
            data: response,
          });
          const message = i18next.t("reminder") + i18next.t("has_been_added");
          customToast(message, toast.TYPE.SUCCESS);
          dispatch(systemActions.isDeleteModalClose(false));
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

// update the item
function updateReminder(id, data) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + CREATE + UPDATE,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    alertsSetupService
      .updateReminder(id, data)
      .then(
        (response) => {
          dispatch({
            type: UPDATE_REMINDER_TABLE,
            data: response,
          });
          const message = i18next.t("reminder") + i18next.t("has_been_updated");
          customToast(message, toast.TYPE.SUCCESS);
          dispatch(systemActions.isDeleteModalClose(false));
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

//  Get all global message without info
function getAllGlobalMessageWithOutInfo() {
  return (dispatch) => {
    alertsSetupService.getAllGlobalMessageWithOutInfo().then(
      (response) => {
        // update allMachine state in machine reducer of common foundation
        dispatch({ type: ALL_GLOBAL_MESSAGE_WITH_OUT_INFO, data: response });
      },
      (error) => {
        dispatch(
          failure(error, RETRIEVE_All + ALL_GLOBAL_MESSAGE_WITH_OUT_INFO)
        );
        customToast(error, toast.TYPE.ERROR);
      }
    );
  };
}

export const alertsSetupActions = {
  addItem,
  updateItem,
  deleteItem,
  getAllItems,
  deleteMultiItems,
  resetAllExportItems,
  getAllItemsForExport,
  deleteAllSelectedItems,
  setFormState,
  addAlertTemplateItem,
  getAllTemplatesByOragnization,
  addReminder,
  updateReminder,
  getAlertModalDataById,
  setAlertModalData,
  getReminderModalDataById,
  setReminderModalData,
  getAllGlobalMessageWithOutInfo,
  setAlertsSetupId,
};
