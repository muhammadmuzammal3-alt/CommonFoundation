import i18next from "i18next";
import { toast } from "react-toastify";
import { systemActions } from "./index";
import { customToast } from "../../../../shared";
import { GENERIC_CRUD } from "../../../../system";
import { servicePointsService } from "../../Services";
import { request, success, failure, custom } from "./utilities";
import { globalSystemConstants, servicePointsConstants } from "../../Constants";

const {
  COMPONENT_NAME,
  ALL_SERVICE_POINTS,
  ALL_ACTIVATION_HISTORY,
  MACHINE_DETAIL,
  SELECTED_CATALOGUE,
  SELECTED_DOWNTIME_CATEGORY,
  IS_CATALOGUE_ASSOCIATED,
  FORM_STATE_OF_TC_SERVICE_POINTS,
  ASSOCIATED_CATALOGUE_SERVICE_POINTS,
  SERVICE_POINTS_RELATED_SERVICES_RULES,
  SERVICE_POINTS_RELATED_SERVICE_GROUPS,
  IS_CATALOGUE_SERVICE_POINT_MODAL_VISIBLE_VALUE,
} = servicePointsConstants;

const { CREATE, UPDATE, RETRIEVE_All, EXPORT_ALL } = GENERIC_CRUD;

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
    servicePointsService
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
    servicePointsService
      .updateItem(id, data)
      .then(
        (response) => {
          const message =
            i18next.t("service_point") + i18next.t("has_been_updated");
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

function getAllServicePoints() {
  return (dispatch) => {
    servicePointsService.getAllServicePoints().then(
      (response) => {
        dispatch({ type: ALL_SERVICE_POINTS, data: response });
      },
      (error) => {
        dispatch(failure(error, RETRIEVE_All + ALL_SERVICE_POINTS));
        customToast(error, toast.TYPE.ERROR);
      }
    );
  };
}

// get all items
function getAllItemsForExport(pageSize, pageIndex, sortBy, filterExpression) {
  return (dispatch) => {
    dispatch(custom(EXPORT_ALL, globalSystemConstants.SPINNER_ACTIVATE));
    servicePointsService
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

function getServiceGroups(id) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + RETRIEVE_All + SERVICE_POINTS_RELATED_SERVICE_GROUPS,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    servicePointsService
      .getServiceGroups(id)
      .then(
        (response) => {
          dispatch({
            type: SERVICE_POINTS_RELATED_SERVICE_GROUPS,
            data: response.items,
          });
        },
        (error) => {
          dispatch(
            failure(error, RETRIEVE_All + SERVICE_POINTS_RELATED_SERVICE_GROUPS)
          );
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME +
              RETRIEVE_All +
              SERVICE_POINTS_RELATED_SERVICE_GROUPS,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}

function setServiceGroups(data) {
  return (dispatch) => {
    dispatch(custom(data, SERVICE_POINTS_RELATED_SERVICE_GROUPS));
  };
}

function resetMachineDetail() {
  return (dispatch) => {
    dispatch(custom({}, MACHINE_DETAIL));
  };
}

function getMachineDetail(id) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + RETRIEVE_All + MACHINE_DETAIL,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    servicePointsService
      .getMachineDetail(id)
      .then(
        (response) => {
          dispatch(systemActions.enableMachineConfigurationDropdown(false));
          dispatch({ type: MACHINE_DETAIL, data: response });
        },
        (error) => {
          dispatch(failure(error, RETRIEVE_All + MACHINE_DETAIL));
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME + RETRIEVE_All + MACHINE_DETAIL,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}

function associatedCatalogueServicePoints(data) {
  return (dispatch) => {
    dispatch(custom(data, ASSOCIATED_CATALOGUE_SERVICE_POINTS));
  };
}

function isCatalogueAssociated(flag) {
  return (dispatch) => {
    dispatch(custom(flag, IS_CATALOGUE_ASSOCIATED));
  };
}

function setSelectedCatalogue(data) {
  return (dispatch) => {
    dispatch(custom(data, SELECTED_CATALOGUE));
  };
}

function setSelectedDowntimeCategory(data) {
  return (dispatch) => {
    dispatch(custom(data, SELECTED_DOWNTIME_CATEGORY));
  };
}

// Update Multiple
function multipleUpdateItem(data, gridState) {
  const { pageSize, index, sortBy, filterExpression } = gridState;
  return (dispatch) => {
    dispatch(request(UPDATE, COMPONENT_NAME));
    dispatch(
      custom(
        COMPONENT_NAME + CREATE + UPDATE,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    servicePointsService
      .multipleUpdateItem(data)
      .then(
        (response) => {
          if (response.items && response.items.length > 0) {
            const message = i18next.t("associated_entity");
            customToast(message, toast.TYPE.WARNING);
            dispatch(associatedCatalogueServicePoints(response.items));
            dispatch(systemActions.isModalFormVisible(false));
            dispatch(isCatalogueAssociated(true));
          } else {
            const message =
              i18next.t("service_point") + i18next.t("has_been_updated");
            customToast(message, toast.TYPE.SUCCESS);
            dispatch(getAllItems(pageSize, index, sortBy, filterExpression));
            dispatch(isCatalogueServicePointModalVisible(false));
            dispatch(isCatalogueAssociated(false));
            dispatch(setSelectedCatalogue(null));
            dispatch(setSelectedDowntimeCategory(null));
          }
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

function isCatalogueServicePointModalVisible(flag) {
  return (dispatch) => {
    dispatch(custom(flag, IS_CATALOGUE_SERVICE_POINT_MODAL_VISIBLE_VALUE));
  };
}

function getAssociatedServicesRules(id) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + RETRIEVE_All + SERVICE_POINTS_RELATED_SERVICES_RULES,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    servicePointsService
      .getServicesRules(id)
      .then(
        (response) => {
          dispatch({
            type: SERVICE_POINTS_RELATED_SERVICES_RULES,
            data: response.items,
          });
        },
        (error) => {
          dispatch(
            failure(error, RETRIEVE_All + SERVICE_POINTS_RELATED_SERVICES_RULES)
          );
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME +
              RETRIEVE_All +
              SERVICE_POINTS_RELATED_SERVICE_GROUPS,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}

function setAssociatedServicesRules(data) {
  return (dispatch) => {
    dispatch(custom(data, SERVICE_POINTS_RELATED_SERVICES_RULES));
  };
}

function getAllActivationHistory(id) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + RETRIEVE_All + ALL_ACTIVATION_HISTORY,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    servicePointsService
      .getAllActivationHistory(id)
      .then(
        (response) => {
          dispatch({
            type: ALL_ACTIVATION_HISTORY,
            data: response.items,
          });
        },
        (error) => {
          dispatch(failure(error, RETRIEVE_All + ALL_ACTIVATION_HISTORY));
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME + RETRIEVE_All + ALL_ACTIVATION_HISTORY,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}

function setFormState(data) {
  return (dispatch) => {
    dispatch(custom(data, FORM_STATE_OF_TC_SERVICE_POINTS));
  };
}

export const servicePointsActions = {
  getAllItems,
  updateItem,
  getAllServicePoints,
  getAllItemsForExport,
  resetAllExportItems,
  getServiceGroups,
  setServiceGroups,
  resetMachineDetail,
  getMachineDetail,
  isCatalogueAssociated,
  associatedCatalogueServicePoints,
  multipleUpdateItem,
  setSelectedCatalogue,
  isCatalogueServicePointModalVisible,
  getAssociatedServicesRules,
  setAssociatedServicesRules,
  getAllActivationHistory,
  setSelectedDowntimeCategory,
  setFormState,
};
