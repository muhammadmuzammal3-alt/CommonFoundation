import { toast } from "react-toastify";
import i18next from "i18next";
import { request, success, failure, custom } from "./utilities";
import { customToast, customDeleteToast } from "../../../../shared";
import { systemActions } from "./index";
import { GENERIC_CRUD } from "../../../../system";
import { globalMessagesService } from "../../Services";
import {
  globalSystemConstants,
  globalMessagesConstants,
} from "../../Constants";
import { userPreferencesActions } from "../../../../redux/actions";

const {
  COMPONENT_NAME,
  ALL_GLOBAL_MESSAGES,
  ALL_CLOSING_GLOBAL_MESSAGES,
  ALL_COLOURS,
} = globalMessagesConstants;
const { CREATE, UPDATE, RETRIEVE_All, DELETE, EXPORT_ALL } = GENERIC_CRUD;

// get all item
function getAllItems(
  pageSize,
  pageIndex,
  sortBy,
  filterExpression,
  filterData
) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + RETRIEVE_All,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    globalMessagesService
      .allItems(pageSize, pageIndex, sortBy, filterExpression, filterData)
      .then(
        (response) => {
          dispatch(success(response, RETRIEVE_All, COMPONENT_NAME));
          dispatch(userPreferencesActions.getTranslations());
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
  const { pageSize, index, sortBy, filterExpression, filterData } = gridState;
  return (dispatch) => {
    dispatch(request(data, CREATE, COMPONENT_NAME));
    dispatch(
      custom(
        COMPONENT_NAME + CREATE + UPDATE,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    globalMessagesService
      .addItem(data)
      .then(
        (response) => {
          const message =
            i18next.t("globalMessages") + i18next.t("has_been_added");
          customToast(message, toast.TYPE.SUCCESS);
          dispatch(success(response, CREATE, COMPONENT_NAME));
          dispatch(systemActions.isModalFormVisible(false));
          dispatch(
            getAllItems(pageSize, index, sortBy, filterExpression, filterData)
          );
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
    globalMessagesService
      .deleteItem(id)
      .then(
        (response) => {
          const message =
            i18next.t("globalMessages") + i18next.t("has_been_deleted");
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
  const { pageSize, sortBy, index, filterExpression, filterData } = gridState;
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + RETRIEVE_All,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    globalMessagesService
      .deleteMultiItems(data)
      .then(
        (response) => {
          customDeleteToast(response, "globalMessages", "globalMessages");
          dispatch(success(response, DELETE, COMPONENT_NAME));
          dispatch(
            getAllItems(pageSize, index, sortBy, filterExpression, filterData)
          );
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
  const { pageSize, index, sortBy, filterExpression, filterData } = gridState;

  return (dispatch) => {
    dispatch(request(id, UPDATE, COMPONENT_NAME));
    dispatch(
      custom(
        COMPONENT_NAME + CREATE + UPDATE,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    globalMessagesService
      .updateItem(id, data)
      .then(
        (response) => {
          const message =
            i18next.t("globalMessages") + i18next.t("has_been_updated");
          customToast(message, toast.TYPE.SUCCESS);
          dispatch(
            getAllItems(pageSize, index, sortBy, filterExpression, filterData)
          );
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
// Update Multiple
function multipleUpdateItem(data, gridState) {
  const { pageSize, index, sortBy, filterExpression, filterData } = gridState;
  return (dispatch) => {
    dispatch(request(UPDATE, COMPONENT_NAME));
    dispatch(
      custom(
        COMPONENT_NAME + CREATE + UPDATE,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    globalMessagesService
      .multipleUpdateItem(data, gridState)
      .then(
        () => {
          const message =
            i18next.t("globalMessages") + i18next.t("has_been_updated");
          customToast(message, toast.TYPE.SUCCESS);
          dispatch(
            getAllItems(pageSize, index, sortBy, filterExpression, filterData)
          );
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
// Update ALL SELECTED Users
function updateAllSelectedItems(data, gridState) {
  const { pageSize, index, sortBy, filterExpression, filterData } = gridState;
  return (dispatch) => {
    dispatch(request(UPDATE, COMPONENT_NAME));
    dispatch(
      custom(
        COMPONENT_NAME + CREATE + UPDATE,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    globalMessagesService
      .updateAllSelectedItems(data, gridState)
      .then(
        () => {
          const message =
            i18next.t("globalMessages") + i18next.t("has_been_updated");
          customToast(message, toast.TYPE.SUCCESS);
          dispatch(
            getAllItems(pageSize, index, sortBy, filterExpression, filterData)
          );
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

// get all items
function getAllItemsForExport(
  pageSize,
  pageIndex,
  sortBy,
  filterExpression,
  filterData
) {
  return (dispatch) => {
    dispatch(custom(EXPORT_ALL, globalSystemConstants.SPINNER_ACTIVATE));
    globalMessagesService
      .allItems(pageSize, pageIndex, sortBy, filterExpression, filterData)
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
    globalMessagesService
      .deleteAllSelectedItems(data, filterExpression)
      .then(
        (response) => {
          const message = `${
            response.deleted + i18next.t("of") + response.total
          } ${
            response.total === 1
              ? i18next.t("globalMessages")
              : i18next.t("globalMessages")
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

function getAllGlobalMessages() {
  return (dispatch) => {
    globalMessagesService.allGlobalMessages().then(
      (response) => {
        dispatch({ type: ALL_GLOBAL_MESSAGES, data: response });
      },
      (error) => {
        dispatch(failure(error, RETRIEVE_All + ALL_GLOBAL_MESSAGES));
        customToast(error, toast.TYPE.ERROR);
      }
    );
  };
}

function getAllClosingGlobalMessages() {
  return (dispatch) => {
    globalMessagesService.getAllClosingGlobalMessages().then(
      (response) => {
        dispatch({ type: ALL_CLOSING_GLOBAL_MESSAGES, data: response });
      },
      (error) => {
        dispatch(failure(error, RETRIEVE_All + ALL_CLOSING_GLOBAL_MESSAGES));
        customToast(error, toast.TYPE.ERROR);
      }
    );
  };
}

function getAllColours() {
  return (dispatch) => {
    globalMessagesService.getAllColours().then(
      (response) => {
        dispatch({ type: ALL_COLOURS, data: response });
      },
      (error) => {
        dispatch(failure(error, RETRIEVE_All + ALL_COLOURS));
        customToast(error, toast.TYPE.ERROR);
      }
    );
  };
}

export const globalMessagesActions = {
  getAllItems,
  addItem,
  deleteItem,
  deleteMultiItems,
  updateItem,
  multipleUpdateItem,
  updateAllSelectedItems,
  getAllItemsForExport,
  resetAllExportItems,
  deleteAllSelectedItems,
  getAllGlobalMessages,
  getAllClosingGlobalMessages,
  getAllColours,
};
