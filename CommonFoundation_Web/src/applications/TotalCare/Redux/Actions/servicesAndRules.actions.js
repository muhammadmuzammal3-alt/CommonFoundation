import { toast } from "react-toastify";
import i18next from "i18next";
import { request, success, failure, custom } from "./utilities";
import { customToast, customDeleteToast } from "../../../../shared";
import { systemActions } from "./index";
import { GENERIC_CRUD } from "../../../../system";
import { servicesAndRulesService } from "../../Services";
import {
  globalSystemConstants,
  servicesAndRulesConstants,
} from "../../Constants";

const {
  COMPONENT_NAME,
  FORM_STATE,
  ALL_SERVICES_RULES,
  ALL_SERVICE_PIONTS_GROUPS,
  SERVICE_ALL_WORKING_SCHEDULE,
  SERVICES_AND_RULES_RELATED_RULES,
  SERVICES_AND_RULES_RELATED_SERVICE_POINTS,
  SERVICES_AND_RULES_RELATED_GLOBAL_MESSAGES,
  SERVICES_AND_RULES_RELATED_SERVICE_PIONTS_GROUPS,
} = servicesAndRulesConstants;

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
    servicesAndRulesService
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
    servicesAndRulesService
      .addItem(data)
      .then(
        (response) => {
          const message =
            i18next.t("services_and_rules") + i18next.t("has_been_added");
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

function deleteMultiItems(data, gridState) {
  const { pageSize, sortBy, index, filterExpression } = gridState;
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + RETRIEVE_All,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    servicesAndRulesService
      .deleteMultiItems(data)
      .then(
        (response) => {
          customDeleteToast(
            response,
            "services_and_rules",
            "services_and_rules"
          );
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
    servicesAndRulesService
      .updateItem(id, data)
      .then(
        (response) => {
          const message =
            i18next.t("services_and_rules") + i18next.t("has_been_updated");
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
    servicesAndRulesService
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
    servicesAndRulesService
      .deleteAllSelectedItems(data, filterExpression)
      .then(
        (response) => {
          const message = `${
            response.deleted + i18next.t("of") + response.total
          } ${
            response.total === 1
              ? i18next.t("services_and_rules")
              : i18next.t("services_and_rules")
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

function getAllServicePointsGroups() {
  return (dispatch) => {
    servicesAndRulesService.allServiceGroups().then(
      (response) => {
        dispatch({ type: ALL_SERVICE_PIONTS_GROUPS, data: response });
      },
      (error) => {
        dispatch(failure(error, RETRIEVE_All + ALL_SERVICE_PIONTS_GROUPS));
        customToast(error, toast.TYPE.ERROR);
      }
    );
  };
}

function getAssociatedServicePoints(id) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME +
          RETRIEVE_All +
          SERVICES_AND_RULES_RELATED_SERVICE_POINTS,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    servicesAndRulesService
      .getAssociatedServicePoints(id)
      .then(
        (response) => {
          dispatch({
            type: SERVICES_AND_RULES_RELATED_SERVICE_POINTS,
            data: response.items,
          });
        },
        (error) => {
          dispatch(
            failure(
              error,
              RETRIEVE_All + SERVICES_AND_RULES_RELATED_SERVICE_POINTS
            )
          );
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME +
              RETRIEVE_All +
              SERVICES_AND_RULES_RELATED_SERVICE_POINTS,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}

function getAssociatedServicePointsGroups(id) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME +
          RETRIEVE_All +
          SERVICES_AND_RULES_RELATED_SERVICE_PIONTS_GROUPS,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    servicesAndRulesService
      .getAssociatedServicePointsGroups(id)
      .then(
        (response) => {
          dispatch({
            type: SERVICES_AND_RULES_RELATED_SERVICE_PIONTS_GROUPS,
            data: response.items,
          });
        },
        (error) => {
          dispatch(
            failure(
              error,
              RETRIEVE_All + SERVICES_AND_RULES_RELATED_SERVICE_PIONTS_GROUPS
            )
          );
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME +
              RETRIEVE_All +
              SERVICES_AND_RULES_RELATED_SERVICE_PIONTS_GROUPS,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}

function getAssociatedRules(id) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + RETRIEVE_All + SERVICES_AND_RULES_RELATED_RULES,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    servicesAndRulesService
      .getAssociatedRules(id)
      .then(
        (response) => {
          dispatch({
            type: SERVICES_AND_RULES_RELATED_RULES,
            data: response.items,
          });
        },
        (error) => {
          dispatch(
            failure(error, RETRIEVE_All + SERVICES_AND_RULES_RELATED_RULES)
          );
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME + RETRIEVE_All + SERVICES_AND_RULES_RELATED_RULES,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}

function setAssociatedServicePointsGroups(data) {
  return (dispatch) => {
    dispatch(custom(data, SERVICES_AND_RULES_RELATED_SERVICE_PIONTS_GROUPS));
  };
}

function setAssociatedServicePoints(data) {
  return (dispatch) => {
    dispatch(custom(data, SERVICES_AND_RULES_RELATED_SERVICE_POINTS));
  };
}

function setAssociatedGlobalMessages(data) {
  return (dispatch) => {
    dispatch(custom(data, SERVICES_AND_RULES_RELATED_GLOBAL_MESSAGES));
  };
}

function setAssociatedServicesRules(data) {
  return (dispatch) => {
    dispatch(custom(data, SERVICES_AND_RULES_RELATED_RULES));
  };
}

function getAllServicesRules() {
  return (dispatch) => {
    servicesAndRulesService.allServicesRules().then(
      (response) => {
        dispatch({ type: ALL_SERVICES_RULES, data: response });
      },
      (error) => {
        dispatch(failure(error, RETRIEVE_All + ALL_SERVICES_RULES));
        customToast(error, toast.TYPE.ERROR);
      }
    );
  };
}

function getAllWorkingSchedules() {
  return (dispatch) => {
    servicesAndRulesService.getAllWorkingSchedules().then(
      (response) => {
        dispatch({ type: SERVICE_ALL_WORKING_SCHEDULE, data: response });
      },
      (error) => {
        dispatch(failure(error, RETRIEVE_All + SERVICE_ALL_WORKING_SCHEDULE));
        customToast(error, toast.TYPE.ERROR);
      }
    );
  };
}

function setFormState(data) {
  return (dispatch) => {
    dispatch(custom(data, FORM_STATE));
  };
}

export const servicesAndRulesActions = {
  getAllItems,
  addItem,
  deleteMultiItems,
  updateItem,
  getAllItemsForExport,
  resetAllExportItems,
  deleteAllSelectedItems,

  getAllWorkingSchedules,
  getAllServicesRules,
  getAllServicePointsGroups,
  getAssociatedRules,
  getAssociatedServicePoints,
  getAssociatedServicePointsGroups,
  setAssociatedServicePoints,
  setAssociatedServicePointsGroups,
  setAssociatedGlobalMessages,
  setAssociatedServicesRules,
  setFormState,
};
