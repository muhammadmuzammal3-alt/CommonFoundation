import { updateObject } from "../../../../shared";
import { GENERIC_CRUD } from "../../../../system";
import {
  globalConstants,
  downtimeMessagesListsConstants,
} from "../../Constants";

// getting the component name and default actions name from defined constants via decomposition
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

const { CREATE, RETRIEVE_All, EXPORT_ALL } = GENERIC_CRUD;

// default state
const initialState = {
  treeData: [],
  tableTreeData:[],
  allOrganizations: [],
  allGlobalMessages: [],
  allDowntimeMessagesList: [],
  downtimeMessagesListsId: null,
  downtimeMessageListDuplicateId:null,
  items: [],
  allItemsForExport: [],
  numberOfPages: 0,
  total: 0,
  currentPage: 0,
  formState: {
    shortDescription: "",
    longDescription: "",
    organizations: [],
  },
};

// manupilating the state based on actions and returning the state
export const downtimeMessagesLists = (state = initialState, action) => {
  switch (action.type) {
    case `${COMPONENT_NAME}_${RETRIEVE_All}${globalConstants.SUCCESS}`:
      return updateObject(state, action.data);
    case `${COMPONENT_NAME}_${RETRIEVE_All}${globalConstants.FAILURE}`:
      return updateObject(state, { items: [] });
    case `${COMPONENT_NAME}_${EXPORT_ALL}${globalConstants.SUCCESS}`:
      return updateObject(state, { allItemsForExport: action.data.items });
    case `${COMPONENT_NAME}_${EXPORT_ALL}${globalConstants.FAILURE}`:
      return updateObject(state, { allItemsForExport: [] });
    case `${COMPONENT_NAME}_${CREATE}${globalConstants.SUCCESS}`:
      const newData = [...state.items];
      newData.push(action.data);
      return updateObject(state, { items: newData, total: state.total + 1 });

    case `${COMPONENT_NAME}_${DOWNTIME_MESSAGES_LIST_TREE_DATA}${globalConstants.SUCCESS}`:
      return updateObject(state, { treeData: action.data });
    case `${COMPONENT_NAME}_${DOWNTIME_MESSAGES_LIST_TREE_DATA}${globalConstants.FAILURE}`:
      return updateObject(state, { treeData: [] });
    case `${COMPONENT_NAME}_${DOWNTIME_MESSAGES_LIST_ADD_TREE_NODE}${globalConstants.SUCCESS}`:
      return updateObject(state, { treeData: action.data });
    case `${COMPONENT_NAME}_${DOWNTIME_MESSAGES_LIST_EDIT_TREE_NODE}${globalConstants.SUCCESS}`:
      return updateObject(state, { treeData: action.data });
    case `${COMPONENT_NAME}_${DOWNTIME_MESSAGES_LIST_MOVE_TREE_NODE}${globalConstants.SUCCESS}`:
      return updateObject(state, { treeData: action.data });
    case `${COMPONENT_NAME}_${DOWNTIME_MESSAGES_LIST_DELETE_TREE_NODE}${globalConstants.SUCCESS}`:
      return updateObject(state, { treeData: action.data });
    case `${COMPONENT_NAME}_${DOWNTIME_MESSAGES_LIST_MOVE_TREE_NODE_UP}${globalConstants.SUCCESS}`:
      return updateObject(state, { treeData: action.data });
    case `${COMPONENT_NAME}_${DOWNTIME_MESSAGES_LIST_MOVE_TREE_NODE_DOWN}${globalConstants.SUCCESS}`:
      return updateObject(state, { treeData: action.data });
    case DOWNTIME_MESSAGES_LIST_UPDATE_TREE_IN_REDUX:
      return updateObject(state, { treeData: action.data });

    case `${COMPONENT_NAME}_${DOWNTIME_MESSAGES_LIST_TABLE_TREE_DATA}${globalConstants.SUCCESS}`:
      return updateObject(state, { tableTreeData: action.data });
    case `${COMPONENT_NAME}_${DOWNTIME_MESSAGES_LIST_TABLE_TREE_DATA}${globalConstants.FAILURE}`:
      return updateObject(state, { tableTreeData: [] });
    case DOWNTIME_MESSAGES_LIST_UPDATE_TABLE_TREE_IN_REDUX:
      return updateObject(state, { tableTreeData: action.data });

    case DOWNTIME_MESSAGES_LISTS_FORM_STATE:
      return updateObject(state, { formState: action.data });
    case DOWNTIME_MESSAGES_LISTS_ALL_ORGANIZATIONS:
      return updateObject(state, { allOrganizations: action.data.items });
    case DOWNTIME_MESSAGES_LIST_ALL_GLOBAL_MESSAGES:
      return updateObject(state, { allGlobalMessages: action.data.items });
    case DOWNTIME_MESSAGES_LISTS_ID:
      return updateObject(state, { downtimeMessagesListsId: action.data });
    case DOWNTIME_MESSAGES_LISTS_DUPLICATE_ID:
      return updateObject(state, { downtimeMessageListDuplicateId: action.data });
    case ALL_DOWNTIME_MESSAGES_LIST:
      return updateObject(state, { allDowntimeMessagesList: action.data.items });
    default:
      return state;
  }
};
