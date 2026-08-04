import { updateObject } from "../../../../shared/utility";
import { GENERIC_CRUD } from "../../../../system/global-enums";
import {
  globalConstants,
  servicePointsUptimeBasicConstants,
} from "../../Constants";

// getting the component name and default actions name from defined constants via decomposition
const {
  COMPONENT_NAME,
  SP_UPTIME_BASIC_MESSAGES,
  MESSAGES_UPDATE_IN_REDUX,
  SP_UPTIME_BASIC_UPTIME_PER_DAY,
  UPTIME_PER_DAY_UPDATE_IN_REDUX,
  SP_UPTIME_BASIC_ALL_ORGANIZATIONS,
  SP_UPTIME_BASIC_ALL_SERVICE_POINTS,
  SP_UPTIME_BASIC_ALL_SERVICE_GROUPS,
} = servicePointsUptimeBasicConstants;

const { RETRIEVE_All, EXPORT_ALL } = GENERIC_CRUD;

// default state
const initialState = {
  allOrganizations: [],
  allServicePoints: [],
  allServiceGroups: [],
  uptimePerDay: [],
  messages: [],

  items: [],
  numberOfPages: 0,
  total: 0,
  currentPage: 0,
  allItemsForExport: [],
};

// manupilating the state based on actions and returning the state
export const servicePointsUptimeBasic = (state = initialState, action) => {
  switch (action.type) {
    case `${COMPONENT_NAME}_${RETRIEVE_All}${globalConstants.SUCCESS}`:
      return updateObject(state, action.data);
    case `${COMPONENT_NAME}_${RETRIEVE_All}${globalConstants.FAILURE}`:
      return updateObject(state, { items: [] });
    case `${COMPONENT_NAME}_${EXPORT_ALL}${globalConstants.SUCCESS}`:
      return updateObject(state, { allItemsForExport: action.data.items });
    case `${COMPONENT_NAME}_${EXPORT_ALL}${globalConstants.FAILURE}`:
      return updateObject(state, { allItemsForExport: [] });
    case SP_UPTIME_BASIC_ALL_ORGANIZATIONS:
      return updateObject(state, { allOrganizations: action.data.items });
    case SP_UPTIME_BASIC_ALL_SERVICE_POINTS:
      return updateObject(state, { allServicePoints: action.data.items });
    case SP_UPTIME_BASIC_ALL_SERVICE_GROUPS:
      return updateObject(state, { allServiceGroups: action.data.items });
    case SP_UPTIME_BASIC_MESSAGES:
      return updateObject(state, { messages: action.data.items });
    case SP_UPTIME_BASIC_UPTIME_PER_DAY:
      return updateObject(state, { uptimePerDay: action.data.items });
    case MESSAGES_UPDATE_IN_REDUX:
      return updateObject(state, { messages: action.data });
    case UPTIME_PER_DAY_UPDATE_IN_REDUX:
      return updateObject(state, { uptimePerDay: action.data });
    default:
      return state;
  }
};
