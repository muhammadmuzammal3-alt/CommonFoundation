import { updateObject } from "../../../../shared";
import { GENERIC_CRUD } from "../../../../system";
import { userConstants, globalConstants } from "../../Constants";

// getting the component name and default actions name from defined constants via decomposition
const { COMPONENT_NAME, USER_ROLES, ASSOCIATED_USERGROUPS, USERS_META_DATA } =
  userConstants;
const { CREATE, UPDATE, RETRIEVE, RETRIEVE_All, DELETE, FILTER, EXPORT_ALL } =
  GENERIC_CRUD;

// default state
const initialState = {
  allUsers: [],
  items: [],
  allItemsForExport: [],
  numberOfPages: 0,
  total: 0,
  currentPage: 0,
  roles: [],
  userGroups: [],
  filterItems: [],
};

// manupilating the state based on actions and returning the state
export const user = (state = initialState, action) => {
  switch (action.type) {
    case `${COMPONENT_NAME}_${RETRIEVE_All}${globalConstants.SUCCESS}`:
      return updateObject(state, action.data);
    case `${COMPONENT_NAME}_${EXPORT_ALL}${globalConstants.SUCCESS}`:
      return updateObject(state, { allItemsForExport: action.data.items });
    case `${COMPONENT_NAME}_${RETRIEVE_All}${globalConstants.FAILURE}`:
      return updateObject(state, { items: [] });
    case `${COMPONENT_NAME}_${EXPORT_ALL}${globalConstants.FAILURE}`:
      return updateObject(state, { allItemsForExport: [] });
    case `${COMPONENT_NAME}_${CREATE}${globalConstants.SUCCESS}`:
      const newData = [...state.items];
      newData.push(action.data);
      return updateObject(state, { items: newData, total: state.total + 1 });
    case `${COMPONENT_NAME}_${DELETE}${globalConstants.SUCCESS}`:
      const itemToDeleted = [...action.data.ids];
      const remainingData = [...state.items].filter(
        (x) => !itemToDeleted.includes(x.id)
      );
      return updateObject(state, {
        items: remainingData,
        total: state.total - itemToDeleted.length,
      });

    case `${COMPONENT_NAME}_${UPDATE}${globalConstants.SUCCESS}`:
      const updatedData = [...state.items];
      const index = updatedData.findIndex((x) => x.id === action.data.id);
      updatedData[index] = { ...updatedData[index], ...action.data.data };
      return updateObject(state, { items: updatedData });
    case `${COMPONENT_NAME}_${FILTER}${globalConstants.SUCCESS}`:
      return updateObject(state, { filterItems: action.data });
    case `${COMPONENT_NAME}_${FILTER}${globalConstants.FAILURE}`:
      return updateObject(state, { filterItems: [] });
    case `${COMPONENT_NAME}_${USER_ROLES}_${RETRIEVE}${globalConstants.SUCCESS}`:
      return updateObject(state, { roles: action.data.items });
    case `${COMPONENT_NAME}_${USER_ROLES}_${DELETE}${globalConstants.REQUEST}`:
      return updateObject(state, { roles: [] });
    case USERS_META_DATA:
      return updateObject(state, { allUsers: action.data.items });
    case ASSOCIATED_USERGROUPS:
      return updateObject(state, { userGroups: action.data });
    default:
      return state;
  }
};
