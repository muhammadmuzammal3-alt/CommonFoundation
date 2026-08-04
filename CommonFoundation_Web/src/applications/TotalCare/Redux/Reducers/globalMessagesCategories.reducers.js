import { updateObject } from "../../../../shared";
import { GENERIC_CRUD } from "../../../../system";
import {
  globalConstants,
  globalMessagesCategoriesConstants,
} from "../../Constants";
// getting the component name and default actions name from defined constants via decomposition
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

// default state
const initialState = {
  treeData: [],
  allGlobalCategories: [],
};

// manupilating the state based on actions and returning the state
export const globalMessagesCategories = (state = initialState, action) => {
  switch (action.type) {
    case `${COMPONENT_NAME}_${RETRIEVE_All}${globalConstants.SUCCESS}`:
      return updateObject(state, { treeData: action.data });
    case `${COMPONENT_NAME}_${RETRIEVE_All}${globalConstants.FAILURE}`:
      return updateObject(state, { treeData: [] });
    case `${COMPONENT_NAME}_${ADD_TREE_NODE}${globalConstants.SUCCESS}`:
      return updateObject(state, { treeData: action.data });
    case `${COMPONENT_NAME}_${EDIT_TREE_NODE}${globalConstants.SUCCESS}`:
      return updateObject(state, { treeData: action.data });
    case `${COMPONENT_NAME}_${MOVE_TREE_NODE}${globalConstants.SUCCESS}`:
      return updateObject(state, { treeData: action.data });
    case `${COMPONENT_NAME}_${DELETE_TREE_NODE}${globalConstants.SUCCESS}`:
      return updateObject(state, { treeData: action.data });
    case `${COMPONENT_NAME}_${MOVE_TREE_NODE_UP}${globalConstants.SUCCESS}`:
      return updateObject(state, { treeData: action.data });
    case `${COMPONENT_NAME}_${MOVE_TREE_NODE_DOWN}${globalConstants.SUCCESS}`:
      return updateObject(state, { treeData: action.data });
    case ALL_GLOBAL_CATEGORIES:
      return updateObject(state, { allGlobalCategories: action.data.items });
    case UPDATE_TREE_IN_REDUX:
      return updateObject(state, { treeData: action.data });
    default:
      return state;
  }
};
