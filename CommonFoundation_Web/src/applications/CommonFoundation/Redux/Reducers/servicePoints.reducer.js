import { updateObject } from "../../../../shared";
import { GENERIC_CRUD } from "../../../../system";
import { globalConstants, servicePointsConstants } from "../../Constants";
// getting the component name and default actions name from defined constants via decomposition
const {
  COMPONENT_NAME,
  ACTIVATION_HISTORY,
  SERVICE_POINTS_META_DATA,
  FORM_STATE_OF_SERVICE_POINTS,
  SERVICE_POINTS_RELATED_CONTACT,
  SERVICE_POINTS_RELATED_SERVICE_GROUPS,
} = servicePointsConstants;

const { CREATE, UPDATE, RETRIEVE_All, DELETE, EXPORT_ALL } = GENERIC_CRUD;

// default state
const initialState = {
  contact: [],
  serviceGroups: [],
  allServicePoints: [],
  activationHistory: [],

  formState: {
    name: "",
    code: "",
    ipAddress: "",
    computerName: "",
    inactivationDate: null,
    machine: null,
    location: null,
    holidayProfile: null,
    workingSchedule: null,
    inactivationReason: null,
    isActivated: true,
  },

  items: [],
  allItemsForExport: [],
  numberOfPages: 0,
  total: 0,
  currentPage: 0,
};

// manupilating the state based on actions and returning the state
export const servicePoints = (state = initialState, action) => {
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

    case SERVICE_POINTS_META_DATA:
      return updateObject(state, { allServicePoints: action.data.items });
    case SERVICE_POINTS_RELATED_SERVICE_GROUPS:
      return updateObject(state, { serviceGroups: action.data });
    case ACTIVATION_HISTORY:
      return updateObject(state, { activationHistory: action.data });
    case FORM_STATE_OF_SERVICE_POINTS:
      return updateObject(state, { formState: action.data });

    case SERVICE_POINTS_RELATED_CONTACT:
      return updateObject(state, { contact: action.data });
    case `${SERVICE_POINTS_RELATED_CONTACT}${CREATE}`:
      const newItem = [...state.contact];
      newItem.push(action.data);
      return updateObject(state, { contact: newItem });
    case `${SERVICE_POINTS_RELATED_CONTACT}${UPDATE}`:
      const updatedItem = [...state.contact];
      const itemIndex = updatedItem.findIndex((x) => x.id === action.data.id);
      updatedItem[itemIndex] = {
        ...updatedItem[itemIndex],
        ...action.data,
      };
      return updateObject(state, { contact: updatedItem });
    case "DELETE_CONTACT":
      const updateContact = [...state.contact].filter(
        (x) => x.id !== action.data
      );
      return updateObject(state, {
        contact: updateContact,
      });
    default:
      return state;
  }
};
