import i18next from "i18next";
import { toast } from "react-toastify";
import { systemActions } from "./index";
import { GENERIC_CRUD } from "../../../../system";
import { request, success, failure, custom } from "./utilities";
import { customToast, customDeleteToast } from "../../../../shared";
import { serviceGroupsService, contactsService } from "../../Services";
import { globalSystemConstants, serviceGroupsConstants } from "../../Constants";

const {
  COMPONENT_NAME,
  ASSOCIATED_USERGROUPS,
  SERVICE_GROUPS_META_DATA,
  FORM_STATE_OF_SERVICE_GROUPS,
  SERVICE_GROUPS_RELATED_CONTACT,
  SERVICE_GROUPS_RELATED_SERVICE_POINTS,
} = serviceGroupsConstants;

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
    serviceGroupsService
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
    serviceGroupsService
      .addItem(data)
      .then(
        (response) => {
          const message =
            i18next.t("service_group") + i18next.t("has_been_added");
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
    serviceGroupsService
      .deleteItem(id)
      .then(
        (response) => {
          const message =
            i18next.t("service_group") + i18next.t("has_been_deleted");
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
    // dispatch(request(id, DELETE, COMPONENT_NAME));
    dispatch(
      custom(
        COMPONENT_NAME + RETRIEVE_All,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    serviceGroupsService
      .deleteMultiItems(data)
      .then(
        (response) => {
          customDeleteToast(response, "service_group", "service_groups");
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
    serviceGroupsService
      .updateItem(id, data)
      .then(
        (response) => {
          const message =
            i18next.t("service_group") + i18next.t("has_been_updated");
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

function getAllServiceGroups() {
  return (dispatch) => {
    serviceGroupsService.allServiceGroups().then(
      (response) => {
        dispatch({ type: SERVICE_GROUPS_META_DATA, data: response });
      },
      (error) => {
        dispatch(failure(error, RETRIEVE_All + SERVICE_GROUPS_META_DATA));
        customToast(error, toast.TYPE.ERROR);
      }
    );
  };
}

function resetAllExportItems() {
  return (dispatch) => {
    dispatch(failure(null, EXPORT_ALL, COMPONENT_NAME));
  };
}

function getAllItemsForExport(pageSize, pageIndex, sortBy, filterExpression) {
  return (dispatch) => {
    // dispatch(request("", RETRIEVE_All, COMPONENT_NAME));
    dispatch(custom(EXPORT_ALL, globalSystemConstants.SPINNER_ACTIVATE));
    serviceGroupsService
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
    serviceGroupsService
      .deleteAllSelectedItems(data, filterExpression)
      .then(
        (response) => {
          const message = `${
            response.deleted + i18next.t("of") + response.total
          } ${
            response.total === 1
              ? i18next.t("service_group")
              : i18next.t("service_groups")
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

function getServicePoints(id) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + RETRIEVE_All + SERVICE_GROUPS_RELATED_SERVICE_POINTS,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    serviceGroupsService
      .getServicePoints(id)
      .then(
        (response) => {
          dispatch({
            type: SERVICE_GROUPS_RELATED_SERVICE_POINTS,
            data: response.items,
          });
        },
        (error) => {
          dispatch(
            failure(error, RETRIEVE_All + SERVICE_GROUPS_RELATED_SERVICE_POINTS)
          );
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME +
              RETRIEVE_All +
              SERVICE_GROUPS_RELATED_SERVICE_POINTS,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}

function setServicePoints(data) {
  return (dispatch) => {
    dispatch(custom(data, SERVICE_GROUPS_RELATED_SERVICE_POINTS));
  };
}

function getAssociatedUserGroups(id) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + RETRIEVE_All + ASSOCIATED_USERGROUPS,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    serviceGroupsService
      .getAssociatedUserGroups(id)
      .then(
        (response) => {
          dispatch({
            type: ASSOCIATED_USERGROUPS,
            data: response.items,
          });
        },
        (error) => {
          dispatch(failure(error, RETRIEVE_All + ASSOCIATED_USERGROUPS));
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME + RETRIEVE_All + ASSOCIATED_USERGROUPS,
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
        COMPONENT_NAME + RETRIEVE_All + SERVICE_GROUPS_RELATED_CONTACT,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    serviceGroupsService
      .getAssociatedContact(id)
      .then(
        (response) => {
          dispatch({
            type: SERVICE_GROUPS_RELATED_CONTACT,
            data: response.items,
          });
        },
        (error) => {
          dispatch(
            failure(error, RETRIEVE_All + SERVICE_GROUPS_RELATED_CONTACT)
          );
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME + RETRIEVE_All + SERVICE_GROUPS_RELATED_CONTACT,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}

function setAssociatedUserGroups(data) {
  return (dispatch) => {
    dispatch(custom(data, ASSOCIATED_USERGROUPS));
  };
}

function setAssociatedContact(data) {
  return (dispatch) => {
    dispatch(custom(data, SERVICE_GROUPS_RELATED_CONTACT));
  };
}

function setFormState(data) {
  return (dispatch) => {
    dispatch(custom(data, FORM_STATE_OF_SERVICE_GROUPS));
  };
}

// creating a new item
function addContactItem(data) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + SERVICE_GROUPS_RELATED_CONTACT,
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
            type: SERVICE_GROUPS_RELATED_CONTACT + CREATE,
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
            COMPONENT_NAME + SERVICE_GROUPS_RELATED_CONTACT,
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
        COMPONENT_NAME + SERVICE_GROUPS_RELATED_CONTACT,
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
            type: SERVICE_GROUPS_RELATED_CONTACT + UPDATE,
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
            COMPONENT_NAME + SERVICE_GROUPS_RELATED_CONTACT,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}

export const serviceGroupsActions = {
  getAllItems,
  addItem,
  updateItem,
  deleteItem,
  deleteMultiItems,
  resetAllExportItems,
  getAllItemsForExport,
  deleteAllSelectedItems,
  addContactItem,
  updateContactItem,
  getServicePoints,
  getAllServiceGroups,
  getAssociatedContact,
  getAssociatedUserGroups,
  setFormState,
  setServicePoints,
  setAssociatedContact,
  setAssociatedUserGroups,
};
