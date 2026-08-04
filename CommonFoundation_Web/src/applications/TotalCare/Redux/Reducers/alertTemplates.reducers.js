import { updateObject } from "../../../../shared";
import { GENERIC_CRUD } from "../../../../system";
import { globalConstants, alertTemplatesConstants } from "../../Constants";

// getting the component name and default actions name from defined constants via decomposition
const {
  COMPONENT_NAME,
  FORM_STATE_OF_ALERT_TEMPLATES,
  ALL_COMMUNICATION_CHANNEL,
  COMMUNICATION_CHANNEL_DYNAMIC_FIELDS,
} = alertTemplatesConstants;
const { CREATE, RETRIEVE_All, EXPORT_ALL } = GENERIC_CRUD;

// default state
const initialState = {
  allCommunicationChannel: [],
  communicationChannelDynamicFields: [],

  formState: {
    code: "",
    shortDescription: "",
    longDescription: "",
    organization: null,
    communicationChannel: null,
  },

  items: [],
  allItemsForExport: [],
  numberOfPages: 0,
  total: 0,
  currentPage: 0,
};

// manupilating the state based on actions and returning the state
export const alertTemplates = (state = initialState, action) => {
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
    case COMMUNICATION_CHANNEL_DYNAMIC_FIELDS:
      return updateObject(state, {
        communicationChannelDynamicFields: action.data.items,
      });
    case ALL_COMMUNICATION_CHANNEL:
      return updateObject(state, {
        allCommunicationChannel: action.data.items,
      });
    case FORM_STATE_OF_ALERT_TEMPLATES:
      return updateObject(state, { formState: action.data });
    default:
      return state;
  }
};
