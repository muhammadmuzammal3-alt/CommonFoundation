import { toast } from "react-toastify";
import { success, failure, custom } from "./utilities";
import { customToast } from "../../../../shared";
import { GENERIC_CRUD } from "../../../../system";
import { globalMessagesCategoriesService } from "../../Services";
import {
  globalSystemConstants,
  globalMessagesCategoriesConstants,
} from "../../Constants";
import { userPreferencesActions } from "../../../../redux/actions"; 

const {
  COMPONENT_NAME,
  ADD_TREE_NODE,
  EDIT_TREE_NODE,
  DELETE_TREE_NODE,
  MOVE_TREE_NODE_DOWN,
  MOVE_TREE_NODE_UP,
  MOVE_TREE_NODE,
  ALL_GLOBAL_CATEGORIES,
  UPDATE_TREE_IN_REDUX,
} = globalMessagesCategoriesConstants;
const { RETRIEVE_All } = GENERIC_CRUD;

// get all item
function getTreeData() {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + RETRIEVE_All,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    globalMessagesCategoriesService
      .getTreeData()
      .then(
        (response) => {
          dispatch(success(response.items, RETRIEVE_All, COMPONENT_NAME));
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

// add node in tree
function addNode(node) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + RETRIEVE_All,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    globalMessagesCategoriesService
      .addNode(node)
      .then(
        (response) => {
          dispatch(success(response.items, ADD_TREE_NODE, COMPONENT_NAME));
          dispatch(userPreferencesActions.getTranslations());
        },
        (error) => {
          dispatch(failure(error, ADD_TREE_NODE, COMPONENT_NAME));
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

// edit node in tree
function editNode(id, node) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + RETRIEVE_All,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    globalMessagesCategoriesService
      .editNode(id, node)
      .then(
        (response) => {
          dispatch(success(response.items, EDIT_TREE_NODE, COMPONENT_NAME));
          dispatch(userPreferencesActions.getTranslations());
          customToast(response.key, toast.TYPE.SUCCESS);
        },
        (error) => {
          dispatch(failure(error, EDIT_TREE_NODE, COMPONENT_NAME));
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

// move node in tree
function moveNode(id, node) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + RETRIEVE_All,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    globalMessagesCategoriesService
      .moveNode(id, node)
      .then(
        (response) => {
          dispatch(success(response.items, MOVE_TREE_NODE, COMPONENT_NAME));
          customToast(response.key, toast.TYPE.SUCCESS);
        },
        (error) => {
          dispatch(failure(error, MOVE_TREE_NODE, COMPONENT_NAME));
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

// delete node in tree
function deleteNode(id, data) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + RETRIEVE_All,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    globalMessagesCategoriesService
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
          dispatch(success(response.items, DELETE_TREE_NODE, COMPONENT_NAME));
        },
        (error) => {
          dispatch(failure(error, DELETE_TREE_NODE, COMPONENT_NAME));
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

// move tree node up in tree
function moveTreeNodeUp(id, data) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + RETRIEVE_All,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    globalMessagesCategoriesService
      .moveTreeNodeUp(id, data)
      .then(
        (response) => {
          dispatch(success(response.items, MOVE_TREE_NODE_UP, COMPONENT_NAME));
        },
        (error) => {
          dispatch(failure(error, MOVE_TREE_NODE_UP, COMPONENT_NAME));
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

// move tree node down in tree
function moveTreeNodeDown(id, data) {
  return (dispatch) => {
    dispatch(
      custom(
        COMPONENT_NAME + RETRIEVE_All,
        globalSystemConstants.SPINNER_ACTIVATE
      )
    );
    globalMessagesCategoriesService
      .moveTreeNodeDown(id, data)
      .then(
        (response) => {
          dispatch(
            success(response.items, MOVE_TREE_NODE_DOWN, COMPONENT_NAME)
          );
        },
        (error) => {
          dispatch(failure(error, MOVE_TREE_NODE_DOWN, COMPONENT_NAME));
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

function getAllGlobalCategories() {
  return (dispatch) => {
    globalMessagesCategoriesService.getAllGlobalCategories().then(
      (response) => {
        dispatch({ type: ALL_GLOBAL_CATEGORIES, data: response });
      },
      (error) => {
        dispatch(failure(error, RETRIEVE_All + ALL_GLOBAL_CATEGORIES));
        customToast(error, toast.TYPE.ERROR);
      }
    );
  };
}

function updateTreeInRedux(data) {
  return (dispatch) => {
    dispatch(custom(data, UPDATE_TREE_IN_REDUX));
  };
}

export const globalMessagesCategoriesActions = {
  getTreeData,
  addNode,
  editNode,
  deleteNode,
  moveNode,
  moveTreeNodeUp,
  moveTreeNodeDown,
  getAllGlobalCategories,
  updateTreeInRedux,
};
