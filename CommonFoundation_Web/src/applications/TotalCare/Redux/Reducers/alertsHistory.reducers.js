import { updateObject } from "../../../../shared";
import { GENERIC_CRUD } from "../../../../system";
import { globalConstants, alertsHistoryConstants } from "../../Constants";

// getting the component name and default actions name from defined constants via decomposition
const { COMPONENT_NAME, ALL_STATUS } = alertsHistoryConstants;

const { RETRIEVE_All, EXPORT_ALL } = GENERIC_CRUD;

// default state
const initialState = {
  allAlertTypes: [
    { id: 1, name: "Notification" },
    { id: 2, name: "Reminder" },
  ],
  allStatus: [],
  items: [],
  allItemsForExport: [],
  numberOfPages: 0,
  total: 0,
  currentPage: 0,
};

// manupilating the state based on actions and returning the state
export const alertsHistory = (state = initialState, action) => {
  switch (action.type) {
    case `${COMPONENT_NAME}_${RETRIEVE_All}${globalConstants.SUCCESS}`:
      return updateObject(state, action.data);
    case `${COMPONENT_NAME}_${RETRIEVE_All}${globalConstants.FAILURE}`:
      return updateObject(state, { items: [] });
    case `${COMPONENT_NAME}_${EXPORT_ALL}${globalConstants.SUCCESS}`:
      return updateObject(state, { allItemsForExport: action.data.items });
    case `${COMPONENT_NAME}_${EXPORT_ALL}${globalConstants.FAILURE}`:
      return updateObject(state, { allItemsForExport: [] });

    case ALL_STATUS:
      return updateObject(state, { allStatus: action.data.items });

    default:
      return state;
  }
};
