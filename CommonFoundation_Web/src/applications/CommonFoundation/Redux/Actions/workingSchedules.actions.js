import { toast } from "react-toastify";
import i18next from "i18next";
import { request, success, failure, custom } from "./utilities";
import { customToast, customDeleteToast } from "../../../../shared";
import { systemActions } from "./index";
import { GENERIC_CRUD } from "../../../../system";
import { workingSchedulesService } from "../../Services";
import {
  globalSystemConstants,
  workingSchedulesConstants,
} from "../../Constants";

const {
  COMPONENT_NAME,
  WORKING_SCHEDULES_META_DATA,
  WORKING_SCHEDULE_MACHINE,
  WORKING_SCHEDULE_RELATED_SERVICE_POINTS,
  WORKING_SCHEDULE_RELATED_SERVICE_POINTS_GROUPS
} = workingSchedulesConstants;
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
    workingSchedulesService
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
    workingSchedulesService
      .addItem(data)
      .then(
        (response) => {
          const message =
            i18next.t("working_schedule") + i18next.t("has_been_added");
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
    workingSchedulesService
      .deleteItem(id)
      .then(
        (response) => {
          const message =
            i18next.t("working_schedule") + i18next.t("has_been_deleted");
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
    workingSchedulesService
      .deleteMultiItems(data)
      .then(
        (response) => {
          customDeleteToast(response, "working_schedule", "working_schedules");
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
    workingSchedulesService
      .updateItem(id, data)
      .then(
        (response) => {
          const message =
            i18next.t("working_schedule") + i18next.t("has_been_updated");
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

function getAllWorkingSchedules() {
  return (dispatch) => {
    workingSchedulesService.allWorkingSchedules().then(
      (response) => {
        dispatch({ type: WORKING_SCHEDULES_META_DATA, data: response });
      },
      (error) => {
        dispatch(failure(error, RETRIEVE_All + WORKING_SCHEDULES_META_DATA));
        customToast(error, toast.TYPE.ERROR);
      }
    );
  };
}
function getWorkingScheduleMachines(id) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + RETRIEVE_All + WORKING_SCHEDULE_MACHINE,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    workingSchedulesService
      .getWorkingScheduleMachines(id)
      .then(
        (response) => {
          dispatch({ type: WORKING_SCHEDULE_MACHINE, data: response });
        },
        (error) => {
          dispatch(failure(error, RETRIEVE_All + WORKING_SCHEDULE_MACHINE));
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME + RETRIEVE_All + WORKING_SCHEDULE_MACHINE,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}
// get all items
function getAllItemsForExport(pageSize, pageIndex, sortBy, filterExpression) {
  return (dispatch) => {
    // dispatch(request("", RETRIEVE_All, COMPONENT_NAME));
    dispatch(custom(EXPORT_ALL, globalSystemConstants.SPINNER_ACTIVATE));
    workingSchedulesService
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
    workingSchedulesService
      .deleteAllSelectedItems(data, filterExpression)
      .then(
        (response) => {
          const message = `${response.deleted + i18next.t("of") + response.total
            } ${response.total === 1
              ? i18next.t("working_schedule")
              : i18next.t("working_schedules")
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

function getWorkingScheduleDataById(id) {
  return (dispatch) => {
    dispatch(custom(
      COMPONENT_NAME + RETRIEVE_All + "",
      globalSystemConstants.SPINNER_ACTIVATE
    )
    );
    workingSchedulesService
      .getWorkingScheduleDataById(id)
      .then(
        (response) => {
          dispatch(setAssociatedServicePoints(response.servicePoints));
          dispatch(setAssociatedServicePointsGroups(response.servicePointGroups));
        },
        (error) => {
          dispatch(failure(error, RETRIEVE_All + ""));
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME + RETRIEVE_All +
            "",
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}

function setAssociatedServicePoints(data) {
  return (dispatch) => {
    dispatch(custom(data, WORKING_SCHEDULE_RELATED_SERVICE_POINTS));
  };
}

function setAssociatedServicePointsGroups(data) {
  return (dispatch) => {
    dispatch(custom(data, WORKING_SCHEDULE_RELATED_SERVICE_POINTS_GROUPS));
  };
}

export const workingSchedulesActions = {
  getAllItems,
  addItem,
  deleteItem,
  deleteMultiItems,
  updateItem,
  getWorkingScheduleMachines,
  getAllWorkingSchedules,
  getAllItemsForExport,
  resetAllExportItems,
  deleteAllSelectedItems,

  getWorkingScheduleDataById,
  setAssociatedServicePoints,
  setAssociatedServicePointsGroups,
};
