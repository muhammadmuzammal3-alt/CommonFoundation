import { updateObject } from "../../../../shared";
import { GENERIC_CRUD } from "../../../../system";
import { globalConstants, globalMessagesConstants } from "../../Constants";
// getting the component name and default actions name from defined constants via decomposition
const { COMPONENT_NAME, ALL_GLOBAL_MESSAGES, ALL_CLOSING_GLOBAL_MESSAGES, ALL_COLOURS } =
  globalMessagesConstants;
const { CREATE, UPDATE, RETRIEVE_All, DELETE, EXPORT_ALL } = GENERIC_CRUD;

// default state
const initialState = {
  allGlobalMessages: [],
  allClosingGlobalMessages: [],
  allColours: [],
  items: [],
  allItemsForExport: [],
  numberOfPages: 0,
  total: 0,
  currentPage: 0,
};

// manupilating the state based on actions and returning the state
export const globalMessages = (state = initialState, action) => {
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
    case ALL_GLOBAL_MESSAGES:
      return updateObject(state, { allGlobalMessages: action.data.items });
    case ALL_CLOSING_GLOBAL_MESSAGES:
      return updateObject(state, {
        allClosingGlobalMessages: action.data.items,
      });
    case ALL_COLOURS:
      return updateObject(state, {
        allColours: action.data.items
      });

    default:
      return state;
  }
};
