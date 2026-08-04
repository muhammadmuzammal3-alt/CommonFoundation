import { updateObject } from "../../../../shared";
import { GENERIC_CRUD } from "../../../../system";
import { globalConstants, consolesConstants } from "../../Constants";

// getting the component name and default actions name from defined constants via decomposition
const {
  COMPONENT_NAME,
  ALL_CONSOLES,
  CONSOLES_LOCATIONS,
  CONSOLES_SERVICE_POINTS,
  CONSOLES_SERVICE_GROUPS,
  CONSOLES_GLOBAL_MESSAGES,
  CONSOLES_GLOBAL_CATEGORIES,
  CONSOLES_OPERATIONAL_STATUS,
  CONSOLES_GLOBAL_CATEGORIES_STATE,
} = consolesConstants;

const { CREATE, UPDATE, RETRIEVE_All, DELETE, EXPORT_ALL } = GENERIC_CRUD;

// default state
const initialState = {
  allConsoles: [],
  consolesLocations: [],
  consolesServicePoints: [],
  consolesServiceGroups: [],
  consolesGlobalMessages: [],
  consolesGlobalCategories: [],
  consolesOperationalStatus: [],
  consolesGlobalCategoriesState: [],
  items: [],
  allItemsForExport: [],
  numberOfPages: 0,
  total: 0,
  currentPage: 0,
};

// manupilating the state based on actions and returning the state
export const consoles = (state = initialState, action) => {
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
    case ALL_CONSOLES:
      return updateObject(state, { allConsoles: action.data.items });
    case CONSOLES_LOCATIONS:
      return updateObject(state, { consolesLocations: action.data });
    case CONSOLES_SERVICE_POINTS:
      return updateObject(state, { consolesServicePoints: action.data });
    case CONSOLES_SERVICE_GROUPS:
      return updateObject(state, { consolesServiceGroups: action.data });
    case CONSOLES_GLOBAL_MESSAGES:
      return updateObject(state, { consolesGlobalMessages: action.data });
    case CONSOLES_GLOBAL_CATEGORIES:
      return updateObject(state, { consolesGlobalCategories: action.data });
    case CONSOLES_OPERATIONAL_STATUS:
      return updateObject(state, { consolesOperationalStatus: action.data });
    case CONSOLES_GLOBAL_CATEGORIES_STATE:
      return updateObject(state, {
        consolesGlobalCategoriesState: action.data,
      });
    default:
      return state;
  }
};
