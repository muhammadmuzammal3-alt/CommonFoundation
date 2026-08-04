import { toast } from "react-toastify";
import i18next from "i18next";
import { request, success, failure, custom } from "./utilities";
import { customToast, customDeleteToast } from "../../../../shared";
import { systemActions } from "./index";
import { GENERIC_CRUD } from "../../../../system";
import { roleService } from "../../Services";
import { globalSystemConstants, roleConstants } from "../../Constants";

const {
  COMPONENT_NAME,
  All_SCREEN,
  ROLE_SCREEN,
  SCREEN_ELEMENTS,
  All_SCREEN_ELEMENTS,
  ADD_ROLE_COLUMNS_PRIVILIGES,
  ROLE_COLUMNS_PRIVILIGES,
  ROLES_META,
  ROLE_ID,
  ROLE_DATA,
} = roleConstants;

const { CREATE, UPDATE, RETRIEVE_All, DELETE, RESET, EXPORT_ALL } =
  GENERIC_CRUD;

// Get all roles
function getAllRoles() {
  return (dispatch) => {
    dispatch(request(null, RETRIEVE_All + ROLES_META));

    roleService.allRoles().then(
      (response) => {
        dispatch(success(response, RETRIEVE_All + ROLES_META));
      },
      (error) => {
        dispatch(failure(error, RETRIEVE_All + ROLES_META));
        customToast(error, toast.TYPE.ERROR);
      }
    );
  };
}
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
    roleService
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
function addItem(data,gridState) {
  const { pageSize, index, sortBy, filterExpression } = gridState;
  return (dispatch) => {
    dispatch(request(data, CREATE, COMPONENT_NAME));
    dispatch(
      custom(
        COMPONENT_NAME + CREATE + UPDATE,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    roleService
      .addItem(data)
      .then(
        (response) => {
          const message = i18next.t("role") + i18next.t("has_been_added");
          customToast(message, toast.TYPE.SUCCESS);
          dispatch(success(response, CREATE, COMPONENT_NAME));
          dispatch(setRoleId(response.id));
          dispatch(setRoleData(response));
          dispatch(getAllItems(pageSize, index, sortBy, filterExpression));
          //dispatch(systemActions.isModalFormVisible(false));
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
    roleService
      .deleteItem(id)
      .then(
        (response) => {
          const message = i18next.t("role") + i18next.t("has_been_deleted");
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
function deleteMultiItems(data) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + RETRIEVE_All,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    roleService
      .deleteMultiItems(data)
      .then(
        (response) => {
          customDeleteToast(response, "role", "roles");
          dispatch(success(response, DELETE, COMPONENT_NAME));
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
    roleService
      .updateItem(id, data)
      .then(
        (response) => {
          const message = i18next.t("role") + i18next.t("has_been_updated");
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
function getAllScreenItems() {
  return (dispatch) => {
    dispatch(request("", RETRIEVE_All, `${COMPONENT_NAME}_${All_SCREEN}`));
    dispatch(
      custom(
        `${COMPONENT_NAME}_${All_SCREEN}${RETRIEVE_All}`,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    roleService
      .allScreenItems()
      .then(
        (response) => {
          dispatch(
            success(response, RETRIEVE_All, `${COMPONENT_NAME}_${All_SCREEN}`)
          );
        },
        (error) => {
          dispatch(
            failure(error, RETRIEVE_All, `${COMPONENT_NAME}_${All_SCREEN}`)
          );
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            `${COMPONENT_NAME}_${All_SCREEN}${RETRIEVE_All}`,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}
function getScreenItemsByRoleId(id) {
  return (dispatch) => {
    dispatch(request("", RETRIEVE_All, `${COMPONENT_NAME}_${ROLE_SCREEN}`));
    dispatch(
      custom(
        COMPONENT_NAME + ROLE_SCREEN + RETRIEVE_All,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    roleService
      .allScreenItemsByRoleId(id)
      .then(
        (response) => {
          dispatch(
            success(response, RETRIEVE_All, `${COMPONENT_NAME}_${ROLE_SCREEN}`)
          );
        },
        (error) => {
          dispatch(
            failure(error, RETRIEVE_All, `${COMPONENT_NAME}_${ROLE_SCREEN}`)
          );
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME + ROLE_SCREEN + RETRIEVE_All,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}
function resetScreenItemsByRole() {
  return (dispatch) => {
    dispatch(request(null, RESET, `${COMPONENT_NAME}_${ROLE_SCREEN}`));
  };
}
function addScreenToRoles(id, data) {
  return (dispatch) => {
    dispatch(request(data, CREATE, `${COMPONENT_NAME}_${ROLE_SCREEN}`));
    dispatch(
      custom(
        COMPONENT_NAME + ROLE_SCREEN + RETRIEVE_All,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    roleService
      .addScreenToRoles(id, data)
      .then(
        (response) => {
          const message = i18next.t("screens") + i18next.t("has_been_updated");
          customToast(message, toast.TYPE.SUCCESS);
          dispatch(
            success(response, CREATE, `${COMPONENT_NAME}_${ROLE_SCREEN}`)
          );
        },
        (error) => {
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME + ROLE_SCREEN + RETRIEVE_All,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}
function getAllScreenElementsItems(sId) {
  return (dispatch) => {
    dispatch(
      request("", RETRIEVE_All, `${COMPONENT_NAME}_${All_SCREEN_ELEMENTS}`)
    );
    dispatch(
      custom(
        COMPONENT_NAME + All_SCREEN_ELEMENTS + RETRIEVE_All,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    roleService
      .allScreenElementsByScreenId(sId)
      .then(
        (response) => {
          dispatch(
            success(
              response,
              RETRIEVE_All,
              `${COMPONENT_NAME}_${All_SCREEN_ELEMENTS}`
            )
          );
        },
        (error) => {
          dispatch(
            failure(
              error,
              RETRIEVE_All,
              `${COMPONENT_NAME}_${All_SCREEN_ELEMENTS}`
            )
          );
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME + All_SCREEN_ELEMENTS + RETRIEVE_All,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}
function resetAllScreenElementsItems() {
  return (dispatch) => {
    dispatch(request(null, RESET, `${COMPONENT_NAME}_${All_SCREEN_ELEMENTS}`));
  };
}
function getElementsItemsByScreenId(rId, sId) {
  return (dispatch) => {
    dispatch(request("", RETRIEVE_All, `${COMPONENT_NAME}_${SCREEN_ELEMENTS}`));
    dispatch(
      custom(
        COMPONENT_NAME + All_SCREEN_ELEMENTS + RETRIEVE_All,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    roleService
      .getElementsItemsByScreenId(rId, sId)
      .then(
        (response) => {
          dispatch(
            success(
              response,
              RETRIEVE_All,
              `${COMPONENT_NAME}_${SCREEN_ELEMENTS}`
            )
          );
        },
        (error) => {
          dispatch(
            failure(error, RETRIEVE_All, `${COMPONENT_NAME}_${SCREEN_ELEMENTS}`)
          );
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME + All_SCREEN_ELEMENTS + RETRIEVE_All,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}
function resetElementsItemsByScreenId() {
  return (dispatch) => {
    dispatch(request(null, RESET, `${COMPONENT_NAME}_${SCREEN_ELEMENTS}`));
  };
}
function addElementsToScreen(rId, sId, data) {
  return (dispatch) => {
    dispatch(request(data, CREATE, `${COMPONENT_NAME}_${SCREEN_ELEMENTS}`));
    dispatch(
      custom(
        COMPONENT_NAME + All_SCREEN_ELEMENTS + RETRIEVE_All,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    roleService
      .addElementsToScreen(rId, sId, data)
      .then(
        (response) => {
          const message = i18next.t("elements") + i18next.t("has_been_updated");
          customToast(message, toast.TYPE.SUCCESS);
          dispatch(
            success(response, CREATE, `${COMPONENT_NAME}_${SCREEN_ELEMENTS}`)
          );
        },
        (error) => {
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME + All_SCREEN_ELEMENTS + RETRIEVE_All,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}
function getAllItemsForExport(pageSize, pageIndex, sortBy, filterExpression) {
  return (dispatch) => {
    dispatch(custom(EXPORT_ALL, globalSystemConstants.SPINNER_ACTIVATE));
    roleService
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
    roleService
      .deleteAllSelectedItems(data, filterExpression)
      .then(
        (response) => {
          const message = `${
            response.deleted + i18next.t("of") + response.total
          } ${
            response.total === 1 ? i18next.t("role") : i18next.t("roles")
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
function addColumnsPriviligesToRole(data) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + ADD_ROLE_COLUMNS_PRIVILIGES + CREATE,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    roleService
      .addColumnsPriviligesToRole(data)
      .then(
        (response) => {
          const message = i18next.t("columns") + i18next.t("has_been_updated");
          customToast(message, toast.TYPE.SUCCESS);
          dispatch(
            success(
              response,
              CREATE,
              `${COMPONENT_NAME}_${ADD_ROLE_COLUMNS_PRIVILIGES}`
            )
          );
        },
        (error) => {
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME + ADD_ROLE_COLUMNS_PRIVILIGES + CREATE,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}
function getAllColumnsByScreenId(rId, sId) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + ROLE_COLUMNS_PRIVILIGES + RETRIEVE_All,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    roleService
      .getAllColumnsByScreenId(rId, sId)
      .then(
        (response) => {
          dispatch(
            success(
              response,
              RETRIEVE_All,
              `${COMPONENT_NAME}_${ROLE_COLUMNS_PRIVILIGES}`
            )
          );
        },
        (error) => {
          dispatch(
            failure(
              error,
              RETRIEVE_All,
              `${COMPONENT_NAME}_${ROLE_COLUMNS_PRIVILIGES}`
            )
          );
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME + ROLE_COLUMNS_PRIVILIGES + RETRIEVE_All,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}
function resetColumnsByScreenId() {
  return (dispatch) => {
    dispatch(
      request(null, RESET, `${COMPONENT_NAME}_${ROLE_COLUMNS_PRIVILIGES}`)
    );
  };
}
function setRoleId(id) {
  return (dispatch) => {
    dispatch(custom(id, ROLE_ID));
  };
}
function setRoleData(data) {
  return (dispatch) => {
    dispatch(custom(data, ROLE_DATA));
  };
}
export const roleActions = {
  getAllItems,
  addItem,
  deleteItem,
  deleteMultiItems,
  updateItem,
  getAllItemsForExport,
  resetAllExportItems,
  deleteAllSelectedItems,

  getAllRoles,
  getAllScreenItems,
  getScreenItemsByRoleId,
  resetScreenItemsByRole,
  addScreenToRoles,
  getAllScreenElementsItems,
  getElementsItemsByScreenId,
  resetElementsItemsByScreenId,
  resetAllScreenElementsItems,
  addElementsToScreen,

  getAllColumnsByScreenId,
  addColumnsPriviligesToRole,
  resetColumnsByScreenId,
  setRoleId,
  setRoleData,
};
