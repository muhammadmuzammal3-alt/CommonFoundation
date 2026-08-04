import { toast } from "react-toastify";
import i18next from "i18next";
import { globalService } from "../../applications/CommonFoundation/Services";
import { customToast } from "../../shared/utility";
import { GENERIC_CRUD } from "../../system/global-enums";
import { globalSystemConstants } from "../../applications/CommonFoundation/Constants";
import {
  request,
  success,
  failure,
  custom,
} from "../../applications/CommonFoundation/Redux/Actions/utilities";

const { RETRIEVE_All, EXPORT_ALL, UPDATE } = GENERIC_CRUD;
// for opening and closing the user form

function isModalFormVisible(flag) {
  return (dispatch) => {
    dispatch(custom(flag, globalSystemConstants.VIEW_FORM));
  };
}

function isExportModalClose(flag) {
  return (dispatch) => {
    dispatch(custom(flag, globalSystemConstants.EXPORT_MODAL));
  };
}

function setRowData(data) {
  return (dispatch) => {
    dispatch(custom(data, globalSystemConstants.READONLY_MODAL_FORM));
  };
}

function selectedMachineRows(data) {
  return (dispatch) => {
    dispatch(custom(data, globalSystemConstants.SELECTED_MACHINE_ROWS));
  };
}

function actionDropdown(flag) {
  return (dispatch) => {
    dispatch(custom(flag, globalSystemConstants.ACTION_DROPDOWN));
  };
}

function selectedRows(data) {
  return (dispatch) => {
    dispatch(custom(data, globalSystemConstants.SELECTED_ROWS));
  };
}

function enableMachineConfigurationDropdown(id) {
  return (dispatch) => {
    dispatch(custom(id, globalSystemConstants.MACHINE_CONFIGURATION_DROPDOWN));
  };
}

function toggleAllSelected(flag) {
  return (dispatch) => {
    dispatch(custom(flag, globalSystemConstants.IS_SELECT_ALL));
  };
}

function allRowsCheckBoxToggler(func) {
  return (dispatch) => {
    dispatch(custom(func, globalSystemConstants.ALL_ROWS_TOGGLER));
  };
}

function toggleEverythingSelected(flag) {
  return (dispatch) => {
    dispatch(custom(flag, globalSystemConstants.EVERYTHING_SELECTED));
  };
}

function clearSelectedRows() {
  return (dispatch) => {
    dispatch(custom("", globalSystemConstants.CLEAR_SELECTED_ROWS));
  };
}

function setFilterBanner(data) {
  return (dispatch) => {
    dispatch(custom(data, globalSystemConstants.FILTER_EXPRESSION));
  };
}

function clearFilterBanner(data) {
  return (dispatch) => {
    dispatch(custom(data, globalSystemConstants.CLEAR_FILER));
  };
}

function addApplicationToContainer(name) {
  return (dispatch) => {
    dispatch(custom(name, "APPLICATIONS"));
  };
}

function updateApplicationToContainer(name) {
  return (dispatch) => {
    dispatch(custom(name, "APPLICATIONS_LIST"));
  };
}

function getAllAuditItems(pageSize, pageIndex, sortBy, filterExpression) {
  return (dispatch) => {
    dispatch(request("", RETRIEVE_All, globalSystemConstants.AUDIT_COMPONENT));
    dispatch(
      custom(
        globalSystemConstants.AUDIT_COMPONENT + RETRIEVE_All,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    globalService
      .allAuditItems(pageSize, pageIndex, sortBy, filterExpression)
      .then(
        (response) => {
          dispatch(
            success(
              response,
              RETRIEVE_All,
              globalSystemConstants.AUDIT_COMPONENT
            )
          );
        },
        (error) => {
          dispatch(
            failure(error, RETRIEVE_All, globalSystemConstants.AUDIT_COMPONENT)
          );
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            globalSystemConstants.AUDIT_COMPONENT + RETRIEVE_All,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}

function updateColumnPreferences(data) {
  return (dispatch) => {
    dispatch(custom(data, globalSystemConstants.ALL_COLUMNS_PREFERENCES));
  };
}

function setScreenColumnPreferences(data) {
  return (dispatch) => {
    dispatch(custom(data, globalSystemConstants.SCREEN_COLUMN_PREFERENCES));
  };
}

function setColumnOrder(data) {
  globalService.setColumnOrder(data);
  return (dispatch) => {
    dispatch(
      custom(data.columnNames, globalSystemConstants.SCREEN_COLUMN_ORDER)
    );
  };
}

function setExportAudit(data) {
  return () => {
    globalService.setExportAudit(data).then(() => {});
  };
}

function setScreenColumnHeaders(data) {
  return (dispatch) => {
    dispatch(custom(data, globalSystemConstants.SCREEN_COLUMN_HEADERS));
  };
}

function getAllColumnPreferences(screenId) {
  return (dispatch) => {
    globalService.getAllColumnPreferences(screenId).then(
      (response) => {
        dispatch(
          success(
            response,
            RETRIEVE_All,
            globalSystemConstants.COLUMN_PREFERENCES
          )
        );
      },
      (error) => {
        dispatch(
          failure(error, RETRIEVE_All, globalSystemConstants.COLUMN_PREFERENCES)
        );
      }
    );
  };
}

function setColumnPreferences(data) {
  return () => {
    const { screenId } = data;
    globalService.setColumnPreferences(data).then(() => {
      getAllColumnPreferences(screenId);
    });
  };
}

function getAllAuditItemsForExport(
  pageSize,
  pageIndex,
  sortBy,
  filterExpression
) {
  return (dispatch) => {
    dispatch(custom(EXPORT_ALL, globalSystemConstants.SPINNER_ACTIVATE));
    globalService
      .allAuditItems(pageSize, pageIndex, sortBy, filterExpression)
      .then(
        (response) => {
          dispatch(
            success(response, EXPORT_ALL, globalSystemConstants.AUDIT_COMPONENT)
          );
        },
        (error) => {
          dispatch(
            failure(error, EXPORT_ALL, globalSystemConstants.AUDIT_COMPONENT)
          );
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(custom(EXPORT_ALL, globalSystemConstants.SPINNER_DIACTIVATE));
      });
  };
}

function resetAllAuditItems() {
  return (dispatch) => {
    dispatch(failure(null, EXPORT_ALL, globalSystemConstants.AUDIT_COMPONENT));
  };
}

function setPreferredLocale(id, data) {
  return (dispatch) => {
    dispatch(request("", UPDATE, globalSystemConstants.PREFERENCE_COMPONENT));
    dispatch(
      custom(
        globalSystemConstants.PREFERENCE_COMPONENT + UPDATE,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    globalService
      .setPreferredLocale(id, data)
      .then(
        (response) => {
          dispatch(
            success(
              response,
              UPDATE,
              globalSystemConstants.PREFERENCE_COMPONENT
            )
          );
          const message =
            i18next.t("preferences") + i18next.t("has_been_updated");
          customToast(message, toast.TYPE.SUCCESS);
        },
        (error) => {
          dispatch(
            failure(error, UPDATE, globalSystemConstants.PREFERENCE_COMPONENT)
          );
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            globalSystemConstants.PREFERENCE_COMPONENT + UPDATE,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}
function exportPdf(data, fileName) {
  return (dispatch) => {
    dispatch(
      custom(
        globalSystemConstants.EXPORT_MODAL + RETRIEVE_All,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    globalService
      .pdfExportJsReport(data, fileName)
      .then((response) => {
        dispatch(isExportModalClose(false));
      })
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

function isWizardStepChangeComplete(flag) {
  return (dispatch) => {
    dispatch(custom(flag, globalSystemConstants.WIZARD_STEP_CHANGE));
  };
}

function isModalViewFormClose(flag) {
  return (dispatch) => {
    dispatch(custom(flag, globalSystemConstants.MODAL_VIEW_FORM));
  };
}

function isDeleteModalClose(flag) {
  return (dispatch) => {
    dispatch(custom(flag, globalSystemConstants.DELETE_MODAL));
  };
}

export const systemActions = {
  isModalFormVisible,
  isExportModalClose,
  exportPdf,
  setRowData,
  clearSelectedRows,
  actionDropdown,
  selectedRows,
  getAllAuditItems,
  getAllAuditItemsForExport,
  getAllColumnPreferences,
  setScreenColumnPreferences,
  setColumnOrder,
  setScreenColumnHeaders,
  setColumnPreferences,
  updateColumnPreferences,
  resetAllAuditItems,
  setPreferredLocale,
  selectedMachineRows,
  setExportAudit,
  toggleAllSelected,
  allRowsCheckBoxToggler,
  toggleEverythingSelected,
  setFilterBanner,
  clearFilterBanner,
  enableMachineConfigurationDropdown,
  addApplicationToContainer,
  updateApplicationToContainer,
  isWizardStepChangeComplete,
  isModalViewFormClose,
  isDeleteModalClose,
};
