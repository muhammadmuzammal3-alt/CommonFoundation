import { toast } from "react-toastify";
import i18next from "i18next";
import { request, success, failure, custom } from "./utilities";
import { customToast, customDeleteToast } from "../../../../shared";
import { systemActions } from "./index";
import { GENERIC_CRUD } from "../../../../system";
import { userService } from "../../Services";
import { globalSystemConstants, userConstants } from "../../Constants";

const { COMPONENT_NAME, USER_ROLES, ASSOCIATED_USERGROUPS, USERS_META_DATA } =
  userConstants;
const { CREATE, UPDATE, RETRIEVE, RETRIEVE_All, DELETE, FILTER, EXPORT_ALL } =
  GENERIC_CRUD;

// get all items
function getAllItems(pageSize, pageIndex, sortBy, filterExpression) {
  return (dispatch) => {
    dispatch(request("", RETRIEVE_All, COMPONENT_NAME));
    dispatch(
      custom(
        COMPONENT_NAME + RETRIEVE_All,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    userService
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

// get all items for Export
function getAllItemsForExport(pageSize, pageIndex, sortBy, filterExpression) {
  return (dispatch) => {
    dispatch(custom(EXPORT_ALL, globalSystemConstants.SPINNER_ACTIVATE));
    userService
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

// Adding a new Item
function addItem(data, gridState) {
  const { pageSize, index, sortBy, filterExpression } = gridState;
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + CREATE + UPDATE,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    userService
      .addItem(data, gridState)
      .then(
        (response) => {
          const message = i18next.t("user") + i18next.t("has_been_added");
          customToast(message, toast.TYPE.SUCCESS);
          dispatch(getAllItems(pageSize, index, sortBy, filterExpression));
          dispatch(success(response, CREATE, COMPONENT_NAME));
          dispatch(systemActions.isModalFormVisible(false));
        },
        (error) => {
          customToast(error, toast.TYPE.ERROR);
          systemActions.isModalFormVisible(false);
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

// delete Item
function deleteItem(id) {
  return (dispatch) => {
    dispatch(request(id, DELETE, COMPONENT_NAME));
    dispatch(
      custom(
        COMPONENT_NAME + RETRIEVE_All,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    userService
      .deleteItem(id)
      .then(
        (response) => {
          const message = i18next.t("user") + i18next.t("has_been_deleted");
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
// delete Item
function deleteMultiItems(data, gridState) {
  const { pageSize, index, filterExpression, sortBy } = gridState;
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + RETRIEVE_All,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    userService
      .deleteMultiItems(data)
      .then(
        (response) => {
          customDeleteToast(response, "user", "users");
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
    userService
      .deleteAllSelectedItems(data, filterExpression)
      .then(
        () => {
          const message =
            (data.ids.length === 1 ? i18next.t("user") : i18next.t("users")) +
            i18next.t("has_been_deleted");
          dispatch(getAllItems(pageSize, index, sortBy, filterExpression));
          customToast(message, toast.TYPE.SUCCESS);
          dispatch(success(data, DELETE, COMPONENT_NAME));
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

// update the Item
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
    userService
      .updateItem(id, data)
      .then(
        (response) => {
          const message = i18next.t("user") + i18next.t("has_been_updated");
          customToast(message, toast.TYPE.SUCCESS);
          dispatch(systemActions.isModalFormVisible(false));
          dispatch(getAllItems(pageSize, index, sortBy, filterExpression));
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

// Update Multiple Users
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
    userService
      .multipleUpdateItem(data, gridState)
      .then(
        () => {
          const message = i18next.t("users") + i18next.t("has_been_updated");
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
// Update ALL SELECTED Users
function updateAllSelectedItems(data, gridState) {
  const { pageSize, index, sortBy, filterExpression } = gridState;
  return (dispatch) => {
    dispatch(request(UPDATE, COMPONENT_NAME));
    dispatch(
      custom(
        COMPONENT_NAME + CREATE + UPDATE,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    userService
      .UpdateAllSelectedItems(data, gridState)
      .then(
        () => {
          const message = i18next.t("users") + i18next.t("has_been_updated");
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
function getAllUsers() {
  return (dispatch) => {
    userService.getAllUsers().then(
      (response) => {
        dispatch({ type: USERS_META_DATA, data: response });
      },
      (error) => {
        dispatch(failure(error, RETRIEVE_All + USERS_META_DATA));
        customToast(error, toast.TYPE.ERROR);
      }
    );
  };
}
// Get all user Roles
function getAllUserRoles(id) {
  return (dispatch) => {
    dispatch(request(null, RETRIEVE, `${COMPONENT_NAME}_${USER_ROLES}`));

    userService.getRoles(id).then(
      (response) => {
        dispatch(
          success(response, RETRIEVE, `${COMPONENT_NAME}_${USER_ROLES}`)
        );
      },
      (error) => {
        dispatch(failure(error, RETRIEVE, `${COMPONENT_NAME}_${USER_ROLES}`));
        customToast(error, toast.TYPE.ERROR);
      }
    );
  };
}

// Reset User Roles
function resetUserRoles() {
  return (dispatch) => {
    dispatch(request(null, DELETE, `${COMPONENT_NAME}_${USER_ROLES}`));
  };
}

// Adding a new Role to an user
function addRoles(id, data) {
  return (dispatch) => {
    dispatch(request(data, CREATE, `${COMPONENT_NAME}_${USER_ROLES}`));
    dispatch(
      custom(
        `${COMPONENT_NAME}_${USER_ROLES}${CREATE}${UPDATE}`,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    userService
      .addRoles(id, data)
      .then(
        (response) => {
          const message = i18next.t("roles") + i18next.t("has_been_added");
          customToast(message, toast.TYPE.SUCCESS);
          dispatch(
            success(response, CREATE, `${COMPONENT_NAME}_${USER_ROLES}`)
          );
        },
        (error) => {
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            `${COMPONENT_NAME}_${USER_ROLES}${CREATE}${UPDATE}`,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}
// Item Filter
function FilterItem(data) {
  return (dispatch) => {
    dispatch(request(null, FILTER, COMPONENT_NAME));

    userService.filterItem(data).then(
      (response) => {
        dispatch(success(response, FILTER, COMPONENT_NAME));
      },
      (error) => {
        customToast(error, toast.TYPE.ERROR);
      }
    );
  };
}

// Reset user items
function resetUserItems() {
  return (dispatch) => {
    dispatch(failure(null, RETRIEVE_All, COMPONENT_NAME));
  };
}

// Reset all user items
function resetAllExportItems() {
  return (dispatch) => {
    dispatch(failure(null, EXPORT_ALL, COMPONENT_NAME));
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
    userService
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
function setAssociatedUserGroups(data) {
  return (dispatch) => {
    dispatch(custom(data, ASSOCIATED_USERGROUPS));
  };
}
export const userActions = {
  getAllItems,
  addItem,
  deleteItem,
  deleteMultiItems,
  updateItem,
  multipleUpdateItem,
  getAllUserRoles,
  getAllUsers,
  addRoles,
  resetUserRoles,
  FilterItem,
  resetUserItems,
  getAllItemsForExport,
  resetAllExportItems,
  deleteAllSelectedItems,
  updateAllSelectedItems,

  getAssociatedUserGroups,
  setAssociatedUserGroups,
};
