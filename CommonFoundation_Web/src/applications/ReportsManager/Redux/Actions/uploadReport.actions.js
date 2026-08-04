import { toast } from "react-toastify";
import i18next from "i18next";
import { request, success, failure, custom } from "./utilities";
import { customToast, customDeleteToast } from "../../../../shared";
import { systemActions, globalActions } from "./index";
import { GENERIC_CRUD } from "../../../../system";
import { uploadReportService } from "../../Services";
import { globalSystemConstants, uploadReportConstants } from "../../Constants";
import { userPreferencesActions } from "../../../../redux/actions";

const { COMPONENT_NAME, ALL_DATA_SOURCE, ALL_REPORTS_TYPE, MODAL_DATA } =
  uploadReportConstants;
const { CREATE, UPDATE, RETRIEVE_All, DELETE, EXPORT_ALL } = GENERIC_CRUD;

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
    uploadReportService
      .allItems(pageSize, pageIndex, sortBy, filterExpression)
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
  const { pageSize, index, sortBy, filterExpression } = gridState;
  return (dispatch) => {
    dispatch(request(data, CREATE, COMPONENT_NAME));
    dispatch(
      custom(
        COMPONENT_NAME + CREATE + UPDATE,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    uploadReportService
      .addItem(data)
      .then(
        (response) => {
          const message = i18next.t("report") + i18next.t("has_been_added");
          customToast(message, toast.TYPE.SUCCESS);
          dispatch(success(response, CREATE, COMPONENT_NAME));
          dispatch(systemActions.isModalFormVisible(false));
          dispatch(getAllItems(pageSize, index, sortBy, filterExpression));
          dispatch(globalActions.getAllReports());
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
  const { pageSize, sortBy, index, filterExpression } = gridState;
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + RETRIEVE_All,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    uploadReportService
      .deleteMultiItems(data)
      .then(
        (response) => {
          customDeleteToast(response, "report", "reports");
          dispatch(success(response, DELETE, COMPONENT_NAME));
          dispatch(getAllItems(pageSize, index, sortBy, filterExpression));
          dispatch(systemActions.selectedRows([]));
          dispatch(globalActions.getAllReports());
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
    uploadReportService
      .updateItem(id, data)
      .then(
        (response) => {
          const message = i18next.t("report") + i18next.t("has_been_updated");
          customToast(message, toast.TYPE.SUCCESS);
          dispatch(getAllItems(pageSize, index, sortBy, filterExpression));
          dispatch(systemActions.isModalFormVisible(false));
          dispatch(success({ response, data, id }, UPDATE, COMPONENT_NAME));
          dispatch(globalActions.getAllReports());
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
    uploadReportService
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
  const { pageSize, index, sortBy, filterExpression } = regrex;

  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + RETRIEVE_All,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    uploadReportService
      .deleteAllSelectedItems(data, filterExpression)
      .then(
        (response) => {
          const message = `${
            response.deleted + i18next.t("of") + response.total
          } ${
            response.total === 1 ? i18next.t("report") : i18next.t("reports")
          }${i18next.t("has_been_deleted")}`;
          dispatch(getAllItems(pageSize, index, sortBy, filterExpression));
          customToast(message, toast.TYPE.SUCCESS);
          dispatch(success(response, DELETE, COMPONENT_NAME));
          dispatch(globalActions.getAllReports());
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

function getAllDataSource() {
  return (dispatch) => {
    uploadReportService.getAllDataSource().then(
      (response) => {
        dispatch({ type: ALL_DATA_SOURCE, data: response });
      },
      (error) => {
        dispatch(failure(error, RETRIEVE_All + ALL_DATA_SOURCE));
        customToast(error, toast.TYPE.ERROR);
      }
    );
  };
}

function getAllReportsType() {
  return (dispatch) => {
    uploadReportService.getAllReportsType().then(
      (response) => {
        dispatch({ type: ALL_REPORTS_TYPE, data: response });
      },
      (error) => {
        dispatch(failure(error, RETRIEVE_All + ALL_REPORTS_TYPE));
        customToast(error, toast.TYPE.ERROR);
      }
    );
  };
}

function getModalDataById(id) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + RETRIEVE_All + MODAL_DATA,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    uploadReportService
      .getModalDataById(id)
      .then(
        (response) => {
          dispatch({
            type: MODAL_DATA,
            data: response,
          });
        },
        (error) => {
          dispatch(failure(error, RETRIEVE_All + MODAL_DATA));
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME + RETRIEVE_All + MODAL_DATA,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}

function setModalData(data) {
  return (dispatch) => {
    dispatch(custom(data, MODAL_DATA));
  };
}

function exportDevExpressReport(data, fileName) {
  return (dispatch) => {
    dispatch(
      custom(
        globalSystemConstants.EXPORT_MODAL + RETRIEVE_All,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    uploadReportService
      .exportDevExpressReport(data, fileName)
      .then((response) => {})
      .finally(() => {
        dispatch(
          custom(
            globalSystemConstants.EXPORT_MODAL + RETRIEVE_All,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}

export const uploadReportActions = {
  getAllItems,
  addItem,
  deleteMultiItems,
  updateItem,
  getAllItemsForExport,
  resetAllExportItems,
  deleteAllSelectedItems,
  getAllDataSource,
  getAllReportsType,
  getModalDataById,
  setModalData,
  exportDevExpressReport,
};
