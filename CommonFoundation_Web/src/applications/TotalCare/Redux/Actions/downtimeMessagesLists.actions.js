import { toast } from "react-toastify";
import i18next from "i18next";
import { request, success, failure, custom } from "./utilities";
import { systemActions } from "./index";
import {
  globalSystemConstants,
  downtimeMessagesListsConstants,
} from "../../Constants";
import { GENERIC_CRUD } from "../../../../system";
import { downtimeMessagesListsService } from "../../Services";
import { customToast, customDeleteToast } from "../../../../shared";
import { userPreferencesActions } from "../../../../redux/actions";

const {
  COMPONENT_NAME,
  ALL_DOWNTIME_MESSAGES_LIST,
  DOWNTIME_MESSAGES_LISTS_ID,
  DOWNTIME_MESSAGES_LISTS_DUPLICATE_ID,
  DOWNTIME_MESSAGES_LISTS_FORM_STATE,
  DOWNTIME_MESSAGES_LISTS_ALL_ORGANIZATIONS,
  DOWNTIME_MESSAGES_LIST_ALL_GLOBAL_MESSAGES,
  DOWNTIME_MESSAGES_LIST_TREE_DATA,
  DOWNTIME_MESSAGES_LIST_TABLE_TREE_DATA,
  DOWNTIME_MESSAGES_LIST_ADD_TREE_NODE,
  DOWNTIME_MESSAGES_LIST_EDIT_TREE_NODE,
  DOWNTIME_MESSAGES_LIST_MOVE_TREE_NODE,
  DOWNTIME_MESSAGES_LIST_DELETE_TREE_NODE,
  DOWNTIME_MESSAGES_LIST_MOVE_TREE_NODE_UP,
  DOWNTIME_MESSAGES_LIST_MOVE_TREE_NODE_DOWN,
  DOWNTIME_MESSAGES_LIST_UPDATE_TREE_IN_REDUX,
  DOWNTIME_MESSAGES_LIST_UPDATE_TABLE_TREE_IN_REDUX,
} = downtimeMessagesListsConstants;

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
    downtimeMessagesListsService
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
function addListSetupItems(data) {
  return (dispatch) => {
    dispatch(request(data, CREATE, COMPONENT_NAME));
    dispatch(
      custom(
        COMPONENT_NAME + globalSystemConstants.WIZARD_STEP_CHANGE,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    dispatch(systemActions.isWizardStepChangeComplete(false));
    downtimeMessagesListsService
      .addListSetupItem(data)
      .then(
        (response) => {
          if (response.id && response.id !== null) {
            dispatch(setDowntimeMessagesListsId(response.id));
          }
          dispatch(success(response, CREATE, COMPONENT_NAME));
        },
        (error) => {
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME + globalSystemConstants.WIZARD_STEP_CHANGE,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
        dispatch(systemActions.isWizardStepChangeComplete(true));
      });
  };
}

// update the item
function updateListSetupItem(id, data) {
  return (dispatch) => {
    dispatch(request(id, UPDATE, COMPONENT_NAME));
    dispatch(
      custom(
        COMPONENT_NAME + globalSystemConstants.WIZARD_STEP_CHANGE,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    dispatch(systemActions.isWizardStepChangeComplete(false));
    downtimeMessagesListsService
      .updateListSetupItem(id, data)
      .then(
        (response) => {
          dispatch(success({ response, data, id }, UPDATE, COMPONENT_NAME));
          dispatch(getTreeData(id));
        },
        (error) => {
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME + globalSystemConstants.WIZARD_STEP_CHANGE,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
        dispatch(systemActions.isWizardStepChangeComplete(true));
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
    downtimeMessagesListsService
      .deleteMultiItems(data)
      .then(
        (response) => {
          customDeleteToast(
            response,
            "downtime_messages_lists",
            "downtime_messages_lists"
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

// get all items
function getAllItemsForExport(pageSize, pageIndex, sortBy, filterExpression) {
  return (dispatch) => {
    dispatch(custom(EXPORT_ALL, globalSystemConstants.SPINNER_ACTIVATE));
    downtimeMessagesListsService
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
    downtimeMessagesListsService
      .deleteAllSelectedItems(data, filterExpression)
      .then(
        (response) => {
          const message = `${
            response.deleted + i18next.t("of") + response.total
          } ${
            response.total === 1
              ? i18next.t("downtime_messages_lists")
              : i18next.t("downtime_messages_lists")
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

function getAllOrganizations() {
  return (dispatch) => {
    downtimeMessagesListsService.getAllOrganizations().then(
      (response) => {
        dispatch({
          type: DOWNTIME_MESSAGES_LISTS_ALL_ORGANIZATIONS,
          data: response,
        });
      },
      (error) => {
        dispatch(
          failure(
            error,
            RETRIEVE_All + DOWNTIME_MESSAGES_LISTS_ALL_ORGANIZATIONS
          )
        );
        customToast(error, toast.TYPE.ERROR);
      }
    );
  };
}

function getAllGlobalMessages() {
  return (dispatch) => {
    downtimeMessagesListsService.getAllGlobalMessages().then(
      (response) => {
        dispatch({
          type: DOWNTIME_MESSAGES_LIST_ALL_GLOBAL_MESSAGES,
          data: response,
        });
      },
      (error) => {
        dispatch(
          failure(
            error,
            RETRIEVE_All + DOWNTIME_MESSAGES_LIST_ALL_GLOBAL_MESSAGES
          )
        );
        customToast(error, toast.TYPE.ERROR);
      }
    );
  };
}

function getAllDowntimeMessagesList() {
  return (dispatch) => {
    downtimeMessagesListsService.getAllDowntimeMessagesList().then(
      (response) => {
        dispatch({
          type: ALL_DOWNTIME_MESSAGES_LIST,
          data: response,
        });
      },
      (error) => {
        dispatch(failure(error, RETRIEVE_All + ALL_DOWNTIME_MESSAGES_LIST));
        customToast(error, toast.TYPE.ERROR);
      }
    );
  };
}

function setDowntimeMessagesListsId(id) {
  return (dispatch) => {
    dispatch(custom(id, DOWNTIME_MESSAGES_LISTS_ID));
  };
}

function setDowntimeMessageListDuplicateId(id) {
  return (dispatch) => {
    dispatch(custom(id, DOWNTIME_MESSAGES_LISTS_DUPLICATE_ID));
  };
}

function setFormState(data) {
  return (dispatch) => {
    dispatch(custom(data, DOWNTIME_MESSAGES_LISTS_FORM_STATE));
  };
}

// ----------------------- start here tree actions ---------------------------

// get all item
function getTreeData(id) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + DOWNTIME_MESSAGES_LIST_TREE_DATA,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    downtimeMessagesListsService
      .getTreeData(id)
      .then(
        (response) => {
          dispatch(
            success(
              response.items,
              DOWNTIME_MESSAGES_LIST_TREE_DATA,
              COMPONENT_NAME
            )
          );
        },
        (error) => {
          dispatch(
            failure(error, DOWNTIME_MESSAGES_LIST_TREE_DATA, COMPONENT_NAME)
          );
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME + DOWNTIME_MESSAGES_LIST_TREE_DATA,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}

// get all Table tree data
function getTableTreeData(id) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + globalSystemConstants.WIZARD_STEP_CHANGE,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    dispatch(systemActions.isWizardStepChangeComplete(false));
    downtimeMessagesListsService
      .getTableTreeData(id)
      .then(
        (response) => {
          dispatch(
            success(
              response.items,
              DOWNTIME_MESSAGES_LIST_TABLE_TREE_DATA,
              COMPONENT_NAME
            )
          );
        },
        (error) => {
          dispatch(
            failure(
              error,
              DOWNTIME_MESSAGES_LIST_TABLE_TREE_DATA,
              COMPONENT_NAME
            )
          );
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME + globalSystemConstants.WIZARD_STEP_CHANGE,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
        dispatch(systemActions.isWizardStepChangeComplete(true));
      });
  };
}

// add node in tree
function addNode(node) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + DOWNTIME_MESSAGES_LIST_TREE_DATA,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    downtimeMessagesListsService
      .addNode(node)
      .then(
        (response) => {
          dispatch(
            success(
              response.items,
              DOWNTIME_MESSAGES_LIST_ADD_TREE_NODE,
              COMPONENT_NAME
            )
          );
          dispatch(userPreferencesActions.getTranslations());
        },
        (error) => {
          dispatch(
            failure(error, DOWNTIME_MESSAGES_LIST_ADD_TREE_NODE, COMPONENT_NAME)
          );
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME + DOWNTIME_MESSAGES_LIST_TREE_DATA,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}

// edit node in tree
function editNode(id, node) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + DOWNTIME_MESSAGES_LIST_TREE_DATA,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    downtimeMessagesListsService
      .editNode(id, node)
      .then(
        (response) => {
          dispatch(
            success(
              response.items,
              DOWNTIME_MESSAGES_LIST_EDIT_TREE_NODE,
              COMPONENT_NAME
            )
          );
          dispatch(userPreferencesActions.getTranslations());
          customToast(response.key, toast.TYPE.SUCCESS);
        },
        (error) => {
          dispatch(
            failure(
              error,
              DOWNTIME_MESSAGES_LIST_EDIT_TREE_NODE,
              COMPONENT_NAME
            )
          );
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME + DOWNTIME_MESSAGES_LIST_TREE_DATA,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}

// delete node in tree
function deleteNode(id, data) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + DOWNTIME_MESSAGES_LIST_TREE_DATA,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    downtimeMessagesListsService
      .deleteNode(id, data)
      .then(
        (response) => {
          if (response.type === 1 || response.type === 3) {
            customToast(response.key, toast.TYPE.WARNING);
          } else if (response.type && response.type === 2) {
            customToast(response.key, toast.TYPE.SUCCESS);
          } else if (response.type && response.type === 4) {
            var message = `There are ${
              response.count ? response.count : ""
            } messages associated with this item.`;
            customToast(message, toast.TYPE.ERROR);
          }
          dispatch(
            success(
              response.items,
              DOWNTIME_MESSAGES_LIST_DELETE_TREE_NODE,
              COMPONENT_NAME
            )
          );
        },
        (error) => {
          dispatch(
            failure(
              error,
              DOWNTIME_MESSAGES_LIST_DELETE_TREE_NODE,
              COMPONENT_NAME
            )
          );
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME + DOWNTIME_MESSAGES_LIST_TREE_DATA,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}

// move node in tree
function moveNode(id, node) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + DOWNTIME_MESSAGES_LIST_TREE_DATA,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    downtimeMessagesListsService
      .moveNode(id, node)
      .then(
        (response) => {
          dispatch(
            success(
              response.items,
              DOWNTIME_MESSAGES_LIST_MOVE_TREE_NODE,
              COMPONENT_NAME
            )
          );
          customToast(response.key, toast.TYPE.SUCCESS);
        },
        (error) => {
          dispatch(
            failure(
              error,
              DOWNTIME_MESSAGES_LIST_MOVE_TREE_NODE,
              COMPONENT_NAME
            )
          );
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME + DOWNTIME_MESSAGES_LIST_TREE_DATA,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}

// move tree node up in tree
function moveTreeNodeUp(id, data) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + DOWNTIME_MESSAGES_LIST_TREE_DATA,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    downtimeMessagesListsService
      .moveTreeNodeUp(id, data)
      .then(
        (response) => {
          dispatch(
            success(
              response.items,
              DOWNTIME_MESSAGES_LIST_MOVE_TREE_NODE_UP,
              COMPONENT_NAME
            )
          );
        },
        (error) => {
          dispatch(
            failure(
              error,
              DOWNTIME_MESSAGES_LIST_MOVE_TREE_NODE_UP,
              COMPONENT_NAME
            )
          );
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME + DOWNTIME_MESSAGES_LIST_TREE_DATA,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}

// move tree node down in tree
function moveTreeNodeDown(id, data) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + DOWNTIME_MESSAGES_LIST_TREE_DATA,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    downtimeMessagesListsService
      .moveTreeNodeDown(id, data)
      .then(
        (response) => {
          dispatch(
            success(
              response.items,
              DOWNTIME_MESSAGES_LIST_MOVE_TREE_NODE_DOWN,
              COMPONENT_NAME
            )
          );
        },
        (error) => {
          dispatch(
            failure(
              error,
              DOWNTIME_MESSAGES_LIST_MOVE_TREE_NODE_DOWN,
              COMPONENT_NAME
            )
          );
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME + DOWNTIME_MESSAGES_LIST_TREE_DATA,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}

function updateTreeInRedux(data) {
  return (dispatch) => {
    dispatch(custom(data, DOWNTIME_MESSAGES_LIST_UPDATE_TREE_IN_REDUX));
  };
}

function updateTableTreeInRedux(data) {
  return (dispatch) => {
    dispatch(custom(data, DOWNTIME_MESSAGES_LIST_UPDATE_TABLE_TREE_IN_REDUX));
  };
}

// move node in tree
function addGlobalMessage(data, tableTreeId) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + DOWNTIME_MESSAGES_LIST_TABLE_TREE_DATA,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    downtimeMessagesListsService
      .addGlobalMessage(data)
      .then(
        (response) => {
          dispatch(getAllGlobalMessages());
          dispatch(getTableTreeData(tableTreeId));
        },
        (error) => {
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME + DOWNTIME_MESSAGES_LIST_TABLE_TREE_DATA,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}

// delete item
function deleteGlobalMessage(id, tableTreeId) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + DOWNTIME_MESSAGES_LIST_TABLE_TREE_DATA,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    downtimeMessagesListsService
      .deleteGlobalMessage(id)
      .then(
        (response) => {
          const message =
            i18next.t("global_message") + i18next.t("has_been_deleted");
          customToast(message, toast.TYPE.SUCCESS);
          dispatch(getAllGlobalMessages());
          dispatch(getTableTreeData(tableTreeId));
        },
        (error) => {
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME + DOWNTIME_MESSAGES_LIST_TABLE_TREE_DATA,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}

// delete item
function changeCategory(data, tableTreeId) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + DOWNTIME_MESSAGES_LIST_TABLE_TREE_DATA,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    downtimeMessagesListsService
      .changeCategory(data)
      .then(
        (response) => {
          dispatch(getTableTreeData(tableTreeId));
        },
        (error) => {
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME + DOWNTIME_MESSAGES_LIST_TABLE_TREE_DATA,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
      });
  };
}

// update the item
function dupicateDowntimeMessageList(id, data) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + globalSystemConstants.WIZARD_STEP_CHANGE,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    dispatch(systemActions.isWizardStepChangeComplete(false));
    downtimeMessagesListsService
      .dupicateDowntimeMessageList(id, data)
      .then(
        (response) => {
          if (response.id && response.id !== null) {
            dispatch(userPreferencesActions.getTranslations());
            dispatch(setDowntimeMessagesListsId(response.id));
            dispatch(getTreeData(response.id));
          }
        },
        (error) => {
          customToast(error, toast.TYPE.ERROR);
        }
      )
      .finally(() => {
        dispatch(
          custom(
            COMPONENT_NAME + globalSystemConstants.WIZARD_STEP_CHANGE,
            globalSystemConstants.SPINNER_DIACTIVATE
          )
        );
        dispatch(systemActions.isWizardStepChangeComplete(true));
      });
  };
}

export const downtimeMessagesListsActions = {
  getAllItems,
  deleteMultiItems,
  resetAllExportItems,
  getAllItemsForExport,
  deleteAllSelectedItems,

  addListSetupItems,
  updateListSetupItem,
  dupicateDowntimeMessageList,
  setFormState,
  setDowntimeMessagesListsId,
  setDowntimeMessageListDuplicateId,
  getAllOrganizations,
  getAllGlobalMessages,
  getAllDowntimeMessagesList,

  getTableTreeData,
  getTreeData,
  addNode,
  editNode,
  deleteNode,
  moveNode,
  moveTreeNodeUp,
  moveTreeNodeDown,
  updateTreeInRedux,
  updateTableTreeInRedux,

  addGlobalMessage,
  changeCategory,
  deleteGlobalMessage,
};
