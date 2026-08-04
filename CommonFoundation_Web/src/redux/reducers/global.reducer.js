import { updateObject } from "../../shared/utility";
import { GENERIC_CRUD } from "../../system/global-enums";
import { globalConstants } from "../../applications/CommonFoundation/Constants";

// getting the component name and default actions name from defined constants via decomposition
const { ROLES_META, SUCCESS, ACTIVATION_REASONS } = globalConstants;
const { RETRIEVE_All } = GENERIC_CRUD;

// default state
const initialState = {
  AllRoles: [],
  AllInactivationReasons: [],
};

// manupilating the state based on actions and returning the state
export const globalData = (state = initialState, action) => {
  switch (action.type) {
    case RETRIEVE_All + ROLES_META + SUCCESS:
      return updateObject(state, { AllRoles: action.data.items });
    case RETRIEVE_All + ACTIVATION_REASONS + SUCCESS:
      return updateObject(state, { AllInactivationReasons: action.data.items });
    default:
      return state;
  }
};
