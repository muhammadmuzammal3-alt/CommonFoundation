import i18next from "i18next";
import { toast } from "react-toastify";
import { systemActions } from "./index";
import { GENERIC_CRUD } from "../../../../system";
import { machineActions } from "./machine.actions";
import { request, success, failure, custom } from "./utilities";
import { customToast, customDeleteToast } from "../../../../shared";
import { servicePointsService, contactsService } from "../../Services";
import { globalSystemConstants, servicePointsConstants } from "../../Constants";

const {
  COMPONENT_NAME,
  ACTIVATION_HISTORY,
  SERVICE_POINTS_META_DATA,
  FORM_STATE_OF_SERVICE_POINTS,
  SERVICE_POINTS_RELATED_CONTACT,
  SERVICE_POINTS_RELATED_SERVICE_GROUPS,
} = servicePointsConstants;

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
    servicePointsService
      .addItem(data)
      .then(
        (response) => {
          const message =
            i18next.t("service_point") + i18next.t("has_been_added");
          customToast(message, toast.TYPE.SUCCESS);
          dispatch(success(response, CREATE, COMPONENT_NAME));
          dispatch(systemActions.isModalFormVisible(false));
          dispatch(machineActions.getAllMachines());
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
    servicePointsService
      .deleteItem(id)
      .then(
        (response) => {
          const message =
            i18next.t("service_point") + i18next.t("has_been_deleted");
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
  const { pageSize, index, sortBy, filterExpression } = gridState;
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + RETRIEVE_All,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    servicePointsService
      .deleteMultiItems(data)
      .then(
        (response) => {
          customDeleteToast(response, "service_point", "service_points");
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
    servicePointsService
      .updateItem(id, data)
      .then(
        (response) => {
          const message =
            i18next.t("service_point") + i18next.t("has_been_updated");
          customToast(message, toast.TYPE.SUCCESS);
          dispatch(getAllItems(pageSize, index, sortBy, filterExpression));
          dispatch(systemActions.isModalFormVisible(false));
          dispatch(machineActions.getAllMachines());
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
        dispatch({ type: SERVICE_POINTS_META_DATA, data: response });
      },
      (error) => {
        dispatch(failure(error, RETRIEVE_All + SERVICE_POINTS_META_DATA));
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
    servicePointsService
      .deleteAllSelectedItems(data, filterExpression)
      .then(
        (response) => {
          const message = `${
            response.deleted + i18next.t("of") + response.total
          } ${
            response.total === 1
              ? i18next.t("service_point")
              : i18next.t("service_points")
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
          const message =
            i18next.t("service_point") + i18next.t("has_been_updated");
          customToast(message, toast.TYPE.SUCCESS);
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

function getActivationHistory(id) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + RETRIEVE_All + ACTIVATION_HISTORY,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    servicePointsService
      .getActivationHistory(id)
      .then(
        (response) => {
          dispatch({
            type: ACTIVATION_HISTORY,
            data: response.items,
          });
        },
        (error) => {
          dispatch(failure(error, RETRIEVE_All + ACTIVATION_HISTORY));
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME + RETRIEVE_All + ACTIVATION_HISTORY,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}

function getAssociatedContact(id) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + RETRIEVE_All + SERVICE_POINTS_RELATED_CONTACT,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    servicePointsService
      .getAssociatedContact(id)
      .then(
        (response) => {
          dispatch({
            type: SERVICE_POINTS_RELATED_CONTACT,
            data: response.items,
          });
        },
        (error) => {
          dispatch(
            failure(error, RETRIEVE_All + SERVICE_POINTS_RELATED_CONTACT)
          );
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME + RETRIEVE_All + SERVICE_POINTS_RELATED_CONTACT,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}

function setAssociatedContact(data) {
  return (dispatch) => {
    dispatch(custom(data, SERVICE_POINTS_RELATED_CONTACT));
  };
}

function setFormState(data) {
  return (dispatch) => {
    dispatch(custom(data, FORM_STATE_OF_SERVICE_POINTS));
  };
}

// creating a new item
function addContactItem(data) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + SERVICE_POINTS_RELATED_CONTACT,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    contactsService
      .addItem(data)
      .then(
        (response) => {
          const message = i18next.t("contact") + i18next.t("has_been_added");
          customToast(message, toast.TYPE.SUCCESS);
          dispatch({
            type: SERVICE_POINTS_RELATED_CONTACT + CREATE,
            data: response,
          });
          dispatch(systemActions.isModalViewFormClose(false));
        },
        (error) => {
          if (error.some((i) => i.includes("@")))
            customToast(
              `${i18next.t("only")} ${error} ${i18next.t(
                "domains_are_allowed"
              )}`,
              toast.TYPE.ERROR
            );
          else customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME + SERVICE_POINTS_RELATED_CONTACT,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}

// update the item
function updateContactItem(id, data) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + SERVICE_POINTS_RELATED_CONTACT,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    contactsService
      .updateItem(id, data)
      .then(
        (response) => {
          const message = i18next.t("contact") + i18next.t("has_been_updated");
          customToast(message, toast.TYPE.SUCCESS);
          dispatch({
            type: SERVICE_POINTS_RELATED_CONTACT + UPDATE,
            data: response,
          });
          dispatch(systemActions.isModalViewFormClose(false));
        },
        (error) => {
          if (error.some((i) => i.includes("@")))
            customToast(
              `${i18next.t("only")} ${error} ${i18next.t(
                "domains_are_allowed"
              )}`,
              toast.TYPE.ERROR
            );
          else customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME + SERVICE_POINTS_RELATED_CONTACT,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}

export const servicePointsActions = {
  getAllItems,
  addItem,
  updateItem,
  deleteItem,
  deleteMultiItems,
  getAllItemsForExport,
  resetAllExportItems,
  deleteAllSelectedItems,
  addContactItem,
  updateContactItem,
  multipleUpdateItem,
  getServiceGroups,
  getAllServicePoints,
  getActivationHistory,
  getAssociatedContact,
  setFormState,
  setServiceGroups,
  setAssociatedContact,
};
