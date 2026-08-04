import { updateObject } from "../../../../shared/utility";
import { GENERIC_CRUD } from "../../../../system/global-enums";
import {
  globalConstants,
  dailyDispensedPiecesPerDenominationConstants,
} from "../../Constants";

// getting the component name and default actions name from defined constants via decomposition
const {
  COMPONENT_NAME,
  DAILY_DISPENSED_PIECES_PER_DENOMINATION_ALL_LOCATION,
  DAILY_DISPENSED_PIECES_PER_DENOMINATION_ALL_SERVICE_POINT,
} = dailyDispensedPiecesPerDenominationConstants;
const { RETRIEVE_All, EXPORT_ALL } = GENERIC_CRUD;

// default state
const initialState = {
  allLocations: [],
  allServicePoints: [],
  dynamicColumns: [],
  items: [],
  numberOfPages: 0,
  total: 0,
  currentPage: 0,
  allItemsForExport: [],
};

// manupilating the state based on actions and returning the state
export const dailyDispensedPiecesPerDenomination = (
  state = initialState,
  action
) => {
  switch (action.type) {
    case `${COMPONENT_NAME}_${RETRIEVE_All}${globalConstants.SUCCESS}`:
      return updateObject(state, action.data);
    case `${COMPONENT_NAME}_${RETRIEVE_All}${globalConstants.FAILURE}`:
      return updateObject(state, { items: [] });
    case `${COMPONENT_NAME}_${EXPORT_ALL}${globalConstants.SUCCESS}`:
      return updateObject(state, { allItemsForExport: action.data.items });
    case `${COMPONENT_NAME}_${EXPORT_ALL}${globalConstants.FAILURE}`:
      return updateObject(state, { allItemsForExport: [] });
    case DAILY_DISPENSED_PIECES_PER_DENOMINATION_ALL_LOCATION:
      return updateObject(state, { allLocations: action.data.locationCodes });
    case DAILY_DISPENSED_PIECES_PER_DENOMINATION_ALL_SERVICE_POINT:
      return updateObject(state, { allServicePoints: action.data.spCodes });
    default:
      return state;
  }
};
