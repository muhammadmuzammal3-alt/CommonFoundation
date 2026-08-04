import { updateObject } from "../../../../shared";
import { GENERIC_CRUD } from "../../../../system";
import { globalConstants, locationConstants } from "../../Constants";

// getting the component name and default actions name from defined constants via decomposition
const {
  COMPONENT_NAME,
  MACHINES_ON_LOCATION,
  FORM_STATE_OF_LOCATION,
  LOCATION_RELATED_CONTACT,
  LOCATION_HOLIDAY_PROFILE,
  LOCATION_WORKING_SCHEDULE,
} = locationConstants;

const { CREATE, UPDATE, RETRIEVE_All, DELETE, EXPORT_ALL } = GENERIC_CRUD;

// default state
const initialState = {
  contact: [],
  allLocation: [],
  allMachinesOnLocation: [],
  locationHolidayProfile: [],
  locationWorkingSchedule: [],

  formState: {
    address: {
      countryName: "",
      cityName: "",
      streetName: "",
      streetNumber: "",
      postCode: "",
      areaId: "",
      countryCode: "",
      stateProvinceRegion: "",
    },
    holidayProfile: null,
    workingSchedule: null,
    organization: null,
  },

  items: [],
  allItemsForExport: [],
  numberOfPages: 0,
  total: 0,
  currentPage: 0,
};

// manupilating the state based on actions and returning the state
export const location = (state = initialState, action) => {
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
    case locationConstants.LOCATION_META_DATA:
      return updateObject(state, { allLocation: action.data });
    case MACHINES_ON_LOCATION:
      return updateObject(state, { allMachinesOnLocation: action.data.items });
    case LOCATION_WORKING_SCHEDULE:
      return updateObject(state, { locationWorkingSchedule: action.data });
    case LOCATION_HOLIDAY_PROFILE:
      return updateObject(state, { locationHolidayProfile: action.data });
    case FORM_STATE_OF_LOCATION:
      return updateObject(state, { formState: action.data });

    case LOCATION_RELATED_CONTACT:
      return updateObject(state, { contact: action.data });
    case `${LOCATION_RELATED_CONTACT}${CREATE}`:
      const newItem = [...state.contact];
      newItem.push(action.data);
      return updateObject(state, { contact: newItem });
    case `${LOCATION_RELATED_CONTACT}${UPDATE}`:
      const updatedItem = [...state.contact];
      const itemIndex = updatedItem.findIndex((x) => x.id === action.data.id);
      updatedItem[itemIndex] = {
        ...updatedItem[itemIndex],
        ...action.data,
      };
      return updateObject(state, { contact: updatedItem });

    case "DELETE_CONTACT":
      const updateContact = [...state.contact].filter((x) => x.id !== action.data);
      return updateObject(state, {
        contact: updateContact,
      });
    default:
      return state;
  }
};
