import i18next from "i18next";
import { toast } from "react-toastify";
import { systemActions } from "./index";
import { contactsService } from "../../Services";
import { GENERIC_CRUD } from "../../../../system";
import { request, success, failure, custom } from "./utilities";
import { customToast, customDeleteToast } from "../../../../shared";
import { globalSystemConstants, contactsConstants } from "../../Constants";

const {
  COMPONENT_NAME,
  ALL_CONTACTS,
  FORM_STATE_OF_CONTACTS,
  CONTACTS_ALL_CONTACT_TYPES,
  CONTATCS_RELATED_LOCATIONS,
  CONTACTS_RELATED_SERVICE_POINTS,
  CONTACTS_RELATED_SERVICE_POINT_GROUPS,
  SELECTED_CONTACT_ID,
  IS_CONTACT_ASSOCIATED,
  ASSOCIATED_CONTACT_COUNT,
} = contactsConstants;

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
    contactsService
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
    contactsService
      .addItem(data)
      .then(
        (response) => {
          const message = i18next.t("contact") + i18next.t("has_been_added");
          customToast(message, toast.TYPE.SUCCESS);
          dispatch(success(response, CREATE, COMPONENT_NAME));
          dispatch(getAllItems(pageSize, index, sortBy, filterExpression));
          dispatch(systemActions.isModalFormVisible(false));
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
    contactsService
      .deleteItem(id)
      .then(
        (response) => {
          const message = i18next.t("contact") + i18next.t("has_been_deleted");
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
    contactsService
      .deleteMultiItems(data)
      .then(
        (response) => {
          customDeleteToast(response, "contact", "contacts");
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
    contactsService
      .updateItem(id, data)
      .then(
        (response) => {
          const message = i18next.t("contact") + i18next.t("has_been_updated");
          customToast(message, toast.TYPE.SUCCESS);
          dispatch(getAllItems(pageSize, index, sortBy, filterExpression));
          dispatch(systemActions.isModalFormVisible(false));
          dispatch(success({ response, data, id }, UPDATE, COMPONENT_NAME));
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
    // dispatch(request("", RETRIEVE_All, COMPONENT_NAME));
    dispatch(custom(EXPORT_ALL, globalSystemConstants.SPINNER_ACTIVATE));
    contactsService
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
    contactsService
      .deleteAllSelectedItems(data, filterExpression)
      .then(
        (response) => {
          const message = `${
            response.deleted + i18next.t("of") + response.total
          } ${
            response.total === 1 ? i18next.t("contact") : i18next.t("contacts")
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
    contactsService
      .multipleUpdateItem(data)
      .then(
        (response) => {
          const message = i18next.t("contact") + i18next.t("has_been_updated");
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

function getAllContacts() {
  return (dispatch) => {
    contactsService.getAllContacts().then(
      (response) => {
        dispatch({ type: ALL_CONTACTS, data: response });
      },
      (error) => {
        dispatch(failure(error, RETRIEVE_All + ALL_CONTACTS));
        customToast(error, toast.TYPE.ERROR);
      }
    );
  };
}

function getAllContactTypes() {
  return (dispatch) => {
    contactsService.getAllContactTypes().then(
      (response) => {
        dispatch({ type: CONTACTS_ALL_CONTACT_TYPES, data: response });
      },
      (error) => {
        dispatch(failure(error, RETRIEVE_All + CONTACTS_ALL_CONTACT_TYPES));
        customToast(error, toast.TYPE.ERROR);
      }
    );
  };
}

function getAssociatedLocations(id) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + RETRIEVE_All + CONTATCS_RELATED_LOCATIONS,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    contactsService
      .getAssociatedLocations(id)
      .then(
        (response) => {
          dispatch({
            type: CONTATCS_RELATED_LOCATIONS,
            data: response.items,
          });
        },
        (error) => {
          dispatch(failure(error, RETRIEVE_All + CONTATCS_RELATED_LOCATIONS));
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME + RETRIEVE_All + CONTATCS_RELATED_LOCATIONS,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}

function getAssociatedServicePoints(id) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + RETRIEVE_All + CONTACTS_RELATED_SERVICE_POINTS,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    contactsService
      .getAssociatedServicePoints(id)
      .then(
        (response) => {
          dispatch({
            type: CONTACTS_RELATED_SERVICE_POINTS,
            data: response.items,
          });
        },
        (error) => {
          dispatch(
            failure(error, RETRIEVE_All + CONTACTS_RELATED_SERVICE_POINTS)
          );
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME + RETRIEVE_All + CONTACTS_RELATED_SERVICE_POINTS,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}

function getAssociatedServicePointGroups(id) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + RETRIEVE_All + CONTACTS_RELATED_SERVICE_POINT_GROUPS,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    contactsService
      .getAssociatedServicePointGroups(id)
      .then(
        (response) => {
          dispatch({
            type: CONTACTS_RELATED_SERVICE_POINT_GROUPS,
            data: response.items,
          });
        },
        (error) => {
          dispatch(
            failure(error, RETRIEVE_All + CONTACTS_RELATED_SERVICE_POINT_GROUPS)
          );
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME +
              RETRIEVE_All +
              CONTACTS_RELATED_SERVICE_POINT_GROUPS,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}

function setAssociatedLocations(data) {
  return (dispatch) => {
    dispatch(custom(data, CONTATCS_RELATED_LOCATIONS));
  };
}

function setAssociatedServicePoints(data) {
  return (dispatch) => {
    dispatch(custom(data, CONTACTS_RELATED_SERVICE_POINTS));
  };
}

function setAssociatedServicePointGroups(data) {
  return (dispatch) => {
    dispatch(custom(data, CONTACTS_RELATED_SERVICE_POINT_GROUPS));
  };
}

function setFormState(data) {
  return (dispatch) => {
    dispatch(custom(data, FORM_STATE_OF_CONTACTS));
  };
}

// Update Multiple
function deleteContact(data) {
  return (dispatch) => {
    dispatch(custom("DELETE_CONTACT", globalSystemConstants.SPINNER_ACTIVATE));
    contactsService
      .deleteContact(data)
      .then(
        (response) => {
          if (response.key === "require_confirmation") {
            dispatch(associatedContactCount(response.items));
            dispatch(systemActions.isDeleteModalClose(false));
            dispatch(isContactAssociated(false));
          } else {
            const message =
              i18next.t("contact") + i18next.t("has_been_deleted");
            customToast(message, toast.TYPE.SUCCESS);
            dispatch({
              type: "DELETE_CONTACT",
              data: response.items,
            });
            dispatch(setSelectedContactId(null));
            dispatch(isContactAssociated(false));
            dispatch(getAllContacts());
          }
        },
        (error) => {
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom("DELETE_CONTACT", globalSystemConstants.SPINNER_DIACTIVATE)
        );
      });
  };
}

function setSelectedContactId(data) {
  return (dispatch) => {
    dispatch(custom(data, SELECTED_CONTACT_ID));
  };
}

function isContactAssociated(data) {
  return (dispatch) => {
    dispatch(custom(data, IS_CONTACT_ASSOCIATED));
  };
}

function associatedContactCount(data) {
  return (dispatch) => {
    dispatch(custom(data, ASSOCIATED_CONTACT_COUNT));
  };
}

export const contactsActions = {
  getAllItems,
  addItem,
  deleteItem,
  updateItem,
  deleteMultiItems,
  resetAllExportItems,
  getAllItemsForExport,
  deleteAllSelectedItems,
  multipleUpdateItem,
  deleteContact,
  getAllContacts,
  getAllContactTypes,
  getAssociatedLocations,
  getAssociatedServicePoints,
  getAssociatedServicePointGroups,
  setAssociatedLocations,
  setAssociatedServicePoints,
  setAssociatedServicePointGroups,
  setFormState,

  setSelectedContactId,
  isContactAssociated,
  associatedContactCount,
};
