import i18next from "i18next";
import { toast } from "react-toastify";
import { systemActions } from "./index";
import { GENERIC_CRUD } from "../../../../system";
import { request, success, failure, custom } from "./utilities";
import { customToast, customDeleteToast } from "../../../../shared";
import { organizationService, contactsService } from "../../Services";
import { globalSystemConstants, organizationConstants } from "../../Constants";

const {
  COMPONENT_NAME,
  ORGANIZATION_ID,
  ALL_DATE_FORMATS,
  ORGANIZATION_META_DATA,
  ALL_THOUSANDS_SEPARATOR,
  FORM_STATE_OF_ORGANIZATION,
  ORGANIZATION_RELATED_CONTACT,
  COMMUNICATION_CHANNEL_SMS,
  COMMUNICATION_CHANNEL_EMAIL,
  COMMUNICATION_CHANNEL_VIBER,
} = organizationConstants;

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
    organizationService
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
    organizationService
      .addItem(data)
      .then(
        (response) => {
          if (response.id && response.id !== null) {
            dispatch(setOrganizationId(response.id));
          }
          const message =
            i18next.t("organization") + i18next.t("has_been_added");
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
    organizationService
      .deleteItem(id)
      .then(
        (response) => {
          const message =
            i18next.t("organization") + i18next.t("has_been_deleted");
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
    organizationService
      .deleteMultiItems(data)
      .then(
        (response) => {
          customDeleteToast(response, "organization", "organizations");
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
    organizationService
      .updateItem(id, data)
      .then(
        (response) => {
          if (response.id && response.id !== null) {
            dispatch(setOrganizationId(response.id));
          }
          const message =
            i18next.t("organization") + i18next.t("has_been_updated");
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

function getAllOrganizations() {
  return (dispatch) => {
    organizationService.allOrganizations().then(
      (response) => {
        dispatch({ type: ORGANIZATION_META_DATA, data: response });
      },
      (error) => {
        dispatch(failure(error, RETRIEVE_All + ORGANIZATION_META_DATA));
        customToast(error, toast.TYPE.ERROR);
      }
    );
  };
}

// get all items
function getAllItemsForExport(pageSize, pageIndex, sortBy, filterExpression) {
  return (dispatch) => {
    dispatch(custom(EXPORT_ALL, globalSystemConstants.SPINNER_ACTIVATE));
    organizationService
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
    organizationService
      .deleteAllSelectedItems(data, filterExpression)
      .then(
        (response) => {
          const message = `${
            response.deleted + i18next.t("of") + response.total
          } ${
            response.total === 1
              ? i18next.t("organization")
              : i18next.t("organizations")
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

function getAllDateFormats() {
  return (dispatch) => {
    organizationService.getAllDateFormats().then(
      (response) => {
        dispatch({ type: ALL_DATE_FORMATS, data: response });
      },
      (error) => {
        dispatch(failure(error, RETRIEVE_All + ALL_DATE_FORMATS));
        customToast(error, toast.TYPE.ERROR);
      }
    );
  };
}

function getAllThousandSeparator() {
  return (dispatch) => {
    organizationService.getAllThousandSeparator().then(
      (response) => {
        dispatch({ type: ALL_THOUSANDS_SEPARATOR, data: response });
      },
      (error) => {
        dispatch(failure(error, RETRIEVE_All + ALL_THOUSANDS_SEPARATOR));
        customToast(error, toast.TYPE.ERROR);
      }
    );
  };
}

function getAssociatedContact(id) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + RETRIEVE_All + ORGANIZATION_RELATED_CONTACT,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    organizationService
      .getAssociatedContact(id)
      .then(
        (response) => {
          dispatch({
            type: ORGANIZATION_RELATED_CONTACT,
            data: response.items,
          });
        },
        (error) => {
          dispatch(failure(error, RETRIEVE_All + ORGANIZATION_RELATED_CONTACT));
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME + RETRIEVE_All + ORGANIZATION_RELATED_CONTACT,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}

function setAssociatedContact(data) {
  return (dispatch) => {
    dispatch(custom(data, ORGANIZATION_RELATED_CONTACT));
  };
}

function setFormState(data) {
  return (dispatch) => {
    dispatch(custom(data, FORM_STATE_OF_ORGANIZATION));
  };
}

// creating a new item
function addContactItem(data) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + ORGANIZATION_RELATED_CONTACT,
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
            type: ORGANIZATION_RELATED_CONTACT + CREATE,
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
            COMPONENT_NAME + ORGANIZATION_RELATED_CONTACT,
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
        COMPONENT_NAME + ORGANIZATION_RELATED_CONTACT,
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
            type: ORGANIZATION_RELATED_CONTACT + UPDATE,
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
            COMPONENT_NAME + ORGANIZATION_RELATED_CONTACT,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}

function setOrganizationId(id) {
  return (dispatch) => {
    dispatch(custom(id, ORGANIZATION_ID));
  };
}

// creating a communication channel SMS
function addCommunictionChannelSms(data, gridState) {
  const { pageSize, index, sortBy, filterExpression } = gridState;
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + COMMUNICATION_CHANNEL_SMS,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    organizationService
      .addCommunictionChannelSms(data)
      .then(
        (response) => {
          const message =
            i18next.t("sms_channel") + i18next.t("has_been_added");
          customToast(message, toast.TYPE.SUCCESS);
          dispatch({ type: COMMUNICATION_CHANNEL_SMS, data: response });
          dispatch(getAllItems(pageSize, index, sortBy, filterExpression));
          dispatch(systemActions.isModalViewFormClose(false));
        },
        (error) => {
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME + COMMUNICATION_CHANNEL_SMS,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}

// update the communication channel SMS
function updateCommunictionChannelSms(id, data, gridState) {
  const { pageSize, index, sortBy, filterExpression } = gridState;
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + COMMUNICATION_CHANNEL_SMS,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    organizationService
      .updateCommunictionChannelSms(id, data)
      .then(
        (response) => {
          const message =
            i18next.t("sms_channel") + i18next.t("has_been_updated");
          customToast(message, toast.TYPE.SUCCESS);
          dispatch({ type: COMMUNICATION_CHANNEL_SMS, data: response });
          dispatch(getAllItems(pageSize, index, sortBy, filterExpression));
          dispatch(systemActions.isModalViewFormClose(false));
        },
        (error) => {
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME + COMMUNICATION_CHANNEL_SMS,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}

// creating a communication channel EMAIL
function addCommunictionChannelEmail(data, gridState) {
  const { pageSize, index, sortBy, filterExpression } = gridState;
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + COMMUNICATION_CHANNEL_EMAIL,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    organizationService
      .addCommunictionChannelEmail(data)
      .then(
        (response) => {
          const message =
            i18next.t("email_channel") + i18next.t("has_been_added");
          customToast(message, toast.TYPE.SUCCESS);
          dispatch({ type: COMMUNICATION_CHANNEL_EMAIL, data: response });
          dispatch(getAllItems(pageSize, index, sortBy, filterExpression));
          dispatch(systemActions.isModalViewFormClose(false));
        },
        (error) => {
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME + COMMUNICATION_CHANNEL_EMAIL,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}

// update communication channel EMAIL
function updateCommunictionChannelEmail(id, data, gridState) {
  const { pageSize, index, sortBy, filterExpression } = gridState;
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + COMMUNICATION_CHANNEL_EMAIL,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    organizationService
      .updateCommunictionChannelEmail(id, data)
      .then(
        (response) => {
          const message =
            i18next.t("email_channel") + i18next.t("has_been_updated");
          customToast(message, toast.TYPE.SUCCESS);
          dispatch({ type: COMMUNICATION_CHANNEL_EMAIL, data: response });
          dispatch(getAllItems(pageSize, index, sortBy, filterExpression));
          dispatch(systemActions.isModalViewFormClose(false));
        },
        (error) => {
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME + COMMUNICATION_CHANNEL_EMAIL,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}

// creating a communication channel VIBER
function addCommunictionChannelViber(data, gridState) {
  const { pageSize, index, sortBy, filterExpression } = gridState;
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + COMMUNICATION_CHANNEL_VIBER,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    organizationService
      .addCommunictionChannelViber(data)
      .then(
        (response) => {
          const message =
            i18next.t("viber_channel") + i18next.t("has_been_added");
          customToast(message, toast.TYPE.SUCCESS);
          dispatch({ type: COMMUNICATION_CHANNEL_VIBER, data: response });
          dispatch(getAllItems(pageSize, index, sortBy, filterExpression));
          dispatch(systemActions.isModalViewFormClose(false));
        },
        (error) => {
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME + COMMUNICATION_CHANNEL_VIBER,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}

// update communication channel VIBER
function updateCommunictionChannelViber(id, data, gridState) {
  const { pageSize, index, sortBy, filterExpression } = gridState;
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + COMMUNICATION_CHANNEL_VIBER,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    organizationService
      .updateCommunictionChannelViber(id, data)
      .then(
        (response) => {
          const message =
            i18next.t("viber_channel") + i18next.t("has_been_updated");
          customToast(message, toast.TYPE.SUCCESS);
          dispatch({ type: COMMUNICATION_CHANNEL_VIBER, data: response });
          dispatch(getAllItems(pageSize, index, sortBy, filterExpression));
          dispatch(systemActions.isModalViewFormClose(false));
        },
        (error) => {
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME + COMMUNICATION_CHANNEL_VIBER,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}

export const organizationActions = {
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
  getAllDateFormats,
  getAllOrganizations,
  getAssociatedContact,
  getAllThousandSeparator,
  setFormState,
  setAssociatedContact,
  setOrganizationId,

  addCommunictionChannelSms,
  addCommunictionChannelEmail,
  addCommunictionChannelViber,
  updateCommunictionChannelSms,
  updateCommunictionChannelEmail,
  updateCommunictionChannelViber,
};
