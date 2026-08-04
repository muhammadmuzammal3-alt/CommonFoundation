import { updateObject } from "../../../../shared";
import { GENERIC_CRUD } from "../../../../system";
import { globalConstants, roleConstants } from "../../Constants";

// getting the component name and default actions name from defined constants via decomposition
const {
  ROLES_META,
  COMPONENT_NAME,
  All_SCREEN,
  ROLE_SCREEN,
  SCREEN_ELEMENTS,
  All_SCREEN_ELEMENTS,
  ROLE_COLUMNS_PRIVILIGES,
  SUCCESS,
  ROLE_ID,
  ROLE_DATA,
} = roleConstants;
const { CREATE, UPDATE, RETRIEVE_All, DELETE, RESET, EXPORT_ALL } =
  GENERIC_CRUD;

// default state
const initialState = {
  items: [],
  allRoles: [],
  allItemsForExport: [],
  allScreenItems: [],
  roleScreenItems: [],
  allScreenElementsItems: [],
  roleScreenElementsItems: [],
  allColumnsByScreenId: [],
  roleId: null,
  roleData: null,
  numberOfPages: 0,
  total: 0,
  currentPage: 0,
};

// manupilating the state based on actions and returning the state
export const role = (state = initialState, action) => {
  switch (action.type) {
    case RETRIEVE_All + ROLES_META + SUCCESS:
      return updateObject(state, { allRoles: action.data.items });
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
    case `${COMPONENT_NAME}_${All_SCREEN}_${RETRIEVE_All}${globalConstants.SUCCESS}`:
      return updateObject(state, { allScreenItems: action.data.items });
    case `${COMPONENT_NAME}_${ROLE_SCREEN}_${RETRIEVE_All}${globalConstants.SUCCESS}`:
      return updateObject(state, { roleScreenItems: action.data.items });
    case `${COMPONENT_NAME}_${ROLE_SCREEN}_${RESET}${globalConstants.REQUEST}`:
      return updateObject(state, { roleScreenItems: [] });
    case `${COMPONENT_NAME}_${All_SCREEN_ELEMENTS}_${RETRIEVE_All}${globalConstants.SUCCESS}`:
      return updateObject(state, { allScreenElementsItems: action.data.items });
    case `${COMPONENT_NAME}_${All_SCREEN_ELEMENTS}_${RESET}${globalConstants.REQUEST}`:
      return updateObject(state, { allScreenElementsItems: [] });
    case `${COMPONENT_NAME}_${SCREEN_ELEMENTS}_${RETRIEVE_All}${globalConstants.SUCCESS}`:
      return updateObject(state, {
        roleScreenElementsItems: action.data.items,
      });
    case `${COMPONENT_NAME}_${SCREEN_ELEMENTS}_${RESET}${globalConstants.REQUEST}`:
      return updateObject(state, { roleScreenElementsItems: [] });
    case `${COMPONENT_NAME}_${ROLE_COLUMNS_PRIVILIGES}_${RETRIEVE_All}${globalConstants.SUCCESS}`:
      return updateObject(state, {
        allColumnsByScreenId: action.data.items,
      });
    case `${COMPONENT_NAME}_${ROLE_COLUMNS_PRIVILIGES}_${RESET}${globalConstants.REQUEST}`:
      return updateObject(state, { allColumnsByScreenId: [] });
    case ROLE_ID:
      return updateObject(state, { roleId: action.data });
    case ROLE_DATA:
      return updateObject(state, { roleData: action.data });
    default:
      return state;
  }
};
