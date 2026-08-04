import { updateObject } from "../../../../shared/utility";
import { GENERIC_CRUD } from "../../../../system/global-enums";
import {
  globalConstants,
  dailyRequestedTransactionsConstants,
} from "../../Constants";

// getting the component name and default actions name from defined constants via decomposition
const {
  COMPONENT_NAME,
  DAILY_REQUESTED_TRANSACTIONS_ALL_LOCATION,
  DAILY_REQUESTED_TRANSACTIONS_ALL_SERVICE_POINT,
  DAILY_REQUESTED_TRANSACTIONS_ALL_ORDER_STATUS,
} = dailyRequestedTransactionsConstants;

const { RETRIEVE_All, EXPORT_ALL } = GENERIC_CRUD;

// default state
const initialState = {
  allOrderStatus: [],
  allLocations: [],
  allServicePoints: [],
  items: [],
  numberOfPages: 0,
  total: 0,
  currentPage: 0,
  allItemsForExport: [],
};

// manupilating the state based on actions and returning the state
export const dailyRequestedTransactions = (state = initialState, action) => {
  switch (action.type) {
    case `${COMPONENT_NAME}_${RETRIEVE_All}${globalConstants.SUCCESS}`:
      return updateObject(state, action.data);
    case `${COMPONENT_NAME}_${RETRIEVE_All}${globalConstants.FAILURE}`:
      return updateObject(state, { items: [] });
    case `${COMPONENT_NAME}_${EXPORT_ALL}${globalConstants.SUCCESS}`:
      return updateObject(state, { allItemsForExport: action.data.items });
    case `${COMPONENT_NAME}_${EXPORT_ALL}${globalConstants.FAILURE}`:
      return updateObject(state, { allItemsForExport: [] });
    case DAILY_REQUESTED_TRANSACTIONS_ALL_LOCATION:
      return updateObject(state, { allLocations: action.data.locationCodes });
    case DAILY_REQUESTED_TRANSACTIONS_ALL_SERVICE_POINT:
      return updateObject(state, { allServicePoints: action.data.spCodes });
    case DAILY_REQUESTED_TRANSACTIONS_ALL_ORDER_STATUS:
      return updateObject(state, { allOrderStatus: action.data.orderStatuses });
    default:
      return state;
  }
};
