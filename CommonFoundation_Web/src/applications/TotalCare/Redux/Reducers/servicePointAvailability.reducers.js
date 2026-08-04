import { updateObject } from "../../../../shared/utility";
import { GENERIC_CRUD } from "../../../../system/global-enums";
import {
  globalConstants,
  servicePointAvailabilityConstants,
} from "../../Constants";

// getting the component name and default actions name from defined constants via decomposition
const {
  COMPONENT_NAME,
  SERVICE_POINT_AVAILABILITY_ALL_SERVICES,
  SERVICE_POINT_AVAILABILITY_ALL_ORGANIZATIONS,
  SERVICE_POINT_AVAILABILITY_ALL_SERVICE_POINTS,
  SERVICE_POINT_AVAILABILITY_ALL_SERVICE_GROUPS,
} = servicePointAvailabilityConstants;

const { RETRIEVE_All, EXPORT_ALL } = GENERIC_CRUD;

// default state
const initialState = {
  allServices: [],
  allOrganizations: [],
  allServicePoints: [],
  allServiceGroups: [],

  items: [],
  numberOfPages: 0,
  total: 0,
  currentPage: 0,
  allItemsForExport: [],
};

// manupilating the state based on actions and returning the state
export const servicePointAvailability = (state = initialState, action) => {
  switch (action.type) {
    case `${COMPONENT_NAME}_${RETRIEVE_All}${globalConstants.SUCCESS}`:
      return updateObject(state, action.data);
    case `${COMPONENT_NAME}_${RETRIEVE_All}${globalConstants.FAILURE}`:
      return updateObject(state, { items: [] });
    case `${COMPONENT_NAME}_${EXPORT_ALL}${globalConstants.SUCCESS}`:
      return updateObject(state, { allItemsForExport: action.data.items });
    case `${COMPONENT_NAME}_${EXPORT_ALL}${globalConstants.FAILURE}`:
      return updateObject(state, { allItemsForExport: [] });
    case SERVICE_POINT_AVAILABILITY_ALL_SERVICES:
      return updateObject(state, { allServices: action.data.items });
    case SERVICE_POINT_AVAILABILITY_ALL_ORGANIZATIONS:
      return updateObject(state, { allOrganizations: action.data.items });
    case SERVICE_POINT_AVAILABILITY_ALL_SERVICE_POINTS:
      return updateObject(state, { allServicePoints: action.data.items });
    case SERVICE_POINT_AVAILABILITY_ALL_SERVICE_GROUPS:
      return updateObject(state, { allServiceGroups: action.data.items });
    default:
      return state;
  }
};
